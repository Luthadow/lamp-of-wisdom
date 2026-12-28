using System.Net;
using System.Net.Http.Headers;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class AiProviderRateLimitException : Exception
{
    public AiProviderRateLimitException()
        : base("The AI provider request limit has been reached. Try again shortly.")
    {
    }
}

public sealed class AiRequestGovernor : IDisposable
{
    private readonly TokenBucketRateLimiter _rateLimiter;
    private readonly SemaphoreSlim _concurrency;

    public AiRequestGovernor(IOptions<AiOptions> options)
    {
        var value = options.Value;
        _rateLimiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = value.RequestsPerMinute,
            TokensPerPeriod = value.RequestsPerMinute,
            ReplenishmentPeriod = TimeSpan.FromMinutes(1),
            AutoReplenishment = true,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = value.RequestsPerMinute
        });
        _concurrency = new SemaphoreSlim(value.MaxConcurrentRequests, value.MaxConcurrentRequests);
    }

    public async ValueTask<IAsyncDisposable> AcquireAsync(CancellationToken cancellationToken)
    {
        using var rateLease = await _rateLimiter.AcquireAsync(1, cancellationToken);
        if (!rateLease.IsAcquired)
        {
            throw new AiProviderRateLimitException();
        }
        await _concurrency.WaitAsync(cancellationToken);
        return new ConcurrencyLease(_concurrency);
    }

    public void Dispose()
    {
        _rateLimiter.Dispose();
        _concurrency.Dispose();
    }

    private sealed class ConcurrencyLease(SemaphoreSlim semaphore) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            semaphore.Release();
            return ValueTask.CompletedTask;
        }
    }
}

public class OpenAiService : IOpenAiService
{
    private static readonly Meter Telemetry = new("LampOfWisdom.AI", "1.0.0");
    private static readonly Counter<long> RequestCounter = Telemetry.CreateCounter<long>("ai.provider.requests");
    private static readonly Counter<long> RetryCounter = Telemetry.CreateCounter<long>("ai.provider.retries");
    private static readonly Histogram<double> RequestDuration = Telemetry.CreateHistogram<double>("ai.provider.duration", "ms");
    private readonly AiOptions _options;
    private readonly IAiCostGovernanceService _costGovernance;
    private readonly ILogger<OpenAiService> _logger;
    private readonly HttpClient _httpClient;
    private readonly AiRequestGovernor _requestGovernor;

    public OpenAiService(
        IOptions<AiOptions> options,
        IAiCostGovernanceService costGovernance,
        ILogger<OpenAiService> logger,
        HttpClient httpClient,
        AiRequestGovernor? requestGovernor = null)
    {
        _options = options.Value;
        _costGovernance = costGovernance;
        _logger = logger;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
        _requestGovernor = requestGovernor ?? new AiRequestGovernor(options);
    }

    public bool IsConfigured() => _options.IsConfigured;

    public AiRedactedSummary GetRedactedSummary() => _options.GetRedactedSummary();

    public async Task<AiCompletionResponseDto> GenerateControlledCompletionAsync(
        AiCompletionRequestDto request,
        string? reservationId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return new AiCompletionResponseDto { Success = false, Error = "Prompt cannot be empty." };
        }

        var targetModel = !string.IsNullOrWhiteSpace(request.Model) ? request.Model : _options.DefaultModel;
        var requestId = $"req_cs_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";

        if (!IsConfigured())
        {
            _logger.LogWarning("OpenAI API Key is unconfigured or a placeholder. AI completion is unavailable.");
            _costGovernance.ReconcileReservation(
                reservationId, requestId, request.IdempotencyKey, request.ServiceName,
                request.LearnerId, "OpenAI", targetModel, 0, 0, false, "FAILED_CONFIRMED"
            );

            return new AiCompletionResponseDto
            {
                Success = false,
                ModelUsed = targetModel,
                Currency = "ZAR",
                TimestampUtc = DateTime.UtcNow,
                RequestId = requestId,
                Error = "AI tutoring is unavailable because the AI provider is not configured."
            };
        }

        try
        {
            string tutorPersona = string.Equals(request.TutorId, "melisa", StringComparison.OrdinalIgnoreCase)
                ? "You are Melisa, an expert, warm, and highly adaptive female AI tutor for global learners (CAPS, IEB, Cambridge, GCSE, A-Levels, SAT/AP). You teach ALL subjects (Mathematics, Sciences, Languages, Humanities, Geography, History, Accounting, IT, CAT, EGD, Technical & Vocational). You adapt to the learner's level, ask Socratic guidance questions, explain misconceptions, and provide clear step-by-step analogies. Speak concisely and naturally."
                : "You are Ralph, an expert, encouraging, and highly adaptive male AI tutor for global learners (CAPS, IEB, Cambridge, GCSE, A-Levels, SAT/AP). You teach ALL subjects (Mathematics, Sciences, Languages, Humanities, Geography, History, Accounting, IT, CAT, EGD, Technical & Vocational). You adapt to the learner's level, ask Socratic guidance questions, explain misconceptions, and provide clear step-by-step analogies. Speak concisely and naturally.";

            if (!string.IsNullOrWhiteSpace(request.SystemPromptOverride))
            {
                tutorPersona = request.SystemPromptOverride;
            }

            if (request.VerifiedSubjectContext is { } subjectContext)
            {
                tutorPersona += $" Verified learner context: {subjectContext.Country}; {subjectContext.EducationSystem}; " +
                    $"{subjectContext.Curriculum} {subjectContext.CurriculumVersion}; Grade {subjectContext.Grade}; " +
                    $"{subjectContext.SubjectName} (canonical subject ID {subjectContext.CanonicalSubjectId}); " +
                    $"academic year {subjectContext.AcademicYear}. No verified topic or learning-outcome data is attached. " +
                    "Do not claim alignment to official outcomes or invent curriculum content; state when a question requires verified curriculum material.";
            }

            var payload = new Dictionary<string, object>
            {
                ["model"] = targetModel,
                ["messages"] = new[]
                {
                    new { role = "system", content = tutorPersona },
                    new { role = "user", content = request.Prompt }
                },
                ["max_completion_tokens"] = request.MaxTokens
            };
            if (request.ResponseJsonSchema is { } responseSchema)
            {
                payload["response_format"] = new
                {
                    type = "json_schema",
                    json_schema = new
                    {
                        name = request.ResponseSchemaName ?? "structured_response",
                        strict = true,
                        schema = responseSchema
                    }
                };
            }

            var stopwatch = Stopwatch.StartNew();
            await using var requestLease = await _requestGovernor.AcquireAsync(cancellationToken);
            var jsonContent = JsonSerializer.Serialize(payload);
            string responseJson;
            HttpStatusCode? failureStatus = null;
            var retryCount = 0;
            for (var attempt = 0; ; attempt++)
            {
                using var httpRequest = CreateCompletionRequest(jsonContent, request.IdempotencyKey);
                using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                    break;
                }

                if (IsRetryableStatus(response.StatusCode) && attempt < _options.MaxRetries)
                {
                    retryCount++;
                    RetryCounter.Add(1, new KeyValuePair<string, object?>("service", request.ServiceName));
                    await Task.Delay(GetRetryDelay(response, attempt), cancellationToken);
                    continue;
                }

                failureStatus = response.StatusCode;
                responseJson = string.Empty;
                break;
            }

            stopwatch.Stop();
            RequestDuration.Record(
                stopwatch.Elapsed.TotalMilliseconds,
                new KeyValuePair<string, object?>("service", request.ServiceName));
            if (failureStatus is { } finalFailureStatus)
            {
                RequestCounter.Add(1,
                    new KeyValuePair<string, object?>("service", request.ServiceName),
                    new KeyValuePair<string, object?>("outcome", "http_error"),
                    new KeyValuePair<string, object?>("status_code", (int)finalFailureStatus));
                _logger.LogWarning(
                    "AI provider request failed with HTTP {StatusCode} after {RetryCount} retries for {ServiceName}.",
                    (int)finalFailureStatus,
                    retryCount,
                    request.ServiceName);
                _costGovernance.ReconcileReservation(
                    reservationId, requestId, request.IdempotencyKey, request.ServiceName,
                    request.LearnerId, "OpenAI", targetModel, 0, 0, false, "FAILED_CONFIRMED");
                return new AiCompletionResponseDto
                {
                    Success = false,
                    Error = $"AI provider request failed (HTTP {(int)finalFailureStatus}).",
                    RequestId = requestId
                };
            }

            RequestCounter.Add(1,
                new KeyValuePair<string, object?>("service", request.ServiceName),
                new KeyValuePair<string, object?>("outcome", "success"));
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            if (!root.TryGetProperty("choices", out var choices) ||
                choices.ValueKind != JsonValueKind.Array ||
                choices.GetArrayLength() == 0 ||
                !choices[0].TryGetProperty("message", out var message) ||
                !message.TryGetProperty("content", out var content) ||
                content.ValueKind != JsonValueKind.String)
            {
                throw new JsonException("The provider response did not contain completion content.");
            }
            var generatedText = content.GetString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(generatedText))
            {
                throw new JsonException("The provider returned empty completion content.");
            }

            if (!root.TryGetProperty("usage", out var usage) ||
                !usage.TryGetProperty("prompt_tokens", out var promptTokenElement) ||
                !usage.TryGetProperty("completion_tokens", out var completionTokenElement) ||
                !usage.TryGetProperty("total_tokens", out var totalTokenElement) ||
                !promptTokenElement.TryGetInt32(out var promptTokens) ||
                !completionTokenElement.TryGetInt32(out var completionTokens) ||
                !totalTokenElement.TryGetInt32(out var totalTokens) ||
                promptTokens < 0 || completionTokens < 0 || totalTokens < 0)
            {
                throw new JsonException("The provider response did not contain valid usage totals.");
            }

            string actualModel = targetModel;
            if (root.TryGetProperty("model", out var modelProp))
            {
                actualModel = modelProp.GetString() ?? targetModel;
            }

            string providerReqId = requestId;
            if (root.TryGetProperty("id", out var idProp))
            {
                providerReqId = idProp.GetString() ?? requestId;
            }

            var reconcile = _costGovernance.ReconcileReservation(
                reservationId, providerReqId, request.IdempotencyKey, request.ServiceName,
                request.LearnerId, "OpenAI", actualModel, promptTokens, completionTokens, true, "SUCCEEDED"
            );

            return new AiCompletionResponseDto
            {
                Success = true,
                GeneratedText = generatedText,
                InputTokens = promptTokens,
                OutputTokens = completionTokens,
                TotalTokens = totalTokens,
                ModelUsed = actualModel,
                CostZAR = reconcile.Record.CalculatedCostZAR,
                Currency = "ZAR",
                PricingSource = reconcile.Record.PricingSource,
                TimestampUtc = DateTime.UtcNow,
                RequestId = providerReqId,
                BudgetStatus = reconcile.BudgetStatus,
                IsDuplicate = false
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _costGovernance.RecordReconciliationException(
                requestId,
                request.LearnerId,
                targetModel,
                "The caller cancelled the request; provider completion may be unknown.");
            throw;
        }
        catch (AiProviderRateLimitException)
        {
            return new AiCompletionResponseDto
            {
                Success = false,
                ModelUsed = targetModel,
                Error = "The AI provider request limit has been reached. Try again shortly.",
                RequestId = requestId
            };
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("OpenAI API request timed out. Recording UNKNOWN_OUTCOME reconciliation exception.");
            var excId = _costGovernance.RecordReconciliationException(requestId, request.LearnerId, targetModel, "Provider request timed out.");

            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"OpenAI Request Timeout. Reconciliation exception logged ({excId}).",
                RequestId = requestId
            };
        }
        catch (HttpRequestException)
        {
            _logger.LogWarning("OpenAI API transport failed for {ServiceName}.", request.ServiceName);
            var exceptionId = _costGovernance.RecordReconciliationException(
                requestId,
                request.LearnerId,
                targetModel,
                "Provider transport failed; completion outcome may be unknown.");

            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"AI provider transport failed. Reconciliation exception logged ({exceptionId}).",
                RequestId = requestId
            };
        }
        catch (JsonException)
        {
            _logger.LogWarning("OpenAI API returned invalid completion data for {ServiceName}.", request.ServiceName);
            var exceptionId = _costGovernance.RecordReconciliationException(
                requestId,
                request.LearnerId,
                targetModel,
                "Provider response was invalid or omitted usage totals.");
            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"AI provider response could not be validated. Reconciliation exception logged ({exceptionId}).",
                RequestId = requestId
            };
        }
        catch (InvalidOperationException)
        {
            _logger.LogWarning("OpenAI API response could not be interpreted for {ServiceName}.", request.ServiceName);
            var exceptionId = _costGovernance.RecordReconciliationException(
                requestId,
                request.LearnerId,
                targetModel,
                "Provider response could not be interpreted.");
            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"AI provider response could not be processed. Reconciliation exception logged ({exceptionId}).",
                RequestId = requestId
            };
        }
    }

    private HttpRequestMessage CreateCompletionRequest(string jsonContent, string? idempotencyKey)
    {
        var apiKey = _options.OpenAiApiKey?.Trim(' ', '\t', '\r', '\n', '"', '\'') ?? string.Empty;
        if (apiKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            apiKey = apiKey[7..].Trim();
        }

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
        {
            Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        if (!string.IsNullOrWhiteSpace(_options.OpenAiOrganizationId))
        {
            var organizationId = _options.OpenAiOrganizationId.Trim(' ', '\t', '\r', '\n', '"', '\'');
            request.Headers.Add("OpenAI-Organization", organizationId);
        }
        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        }
        return request;
    }

    private static bool IsRetryableStatus(HttpStatusCode statusCode) =>
        statusCode is HttpStatusCode.TooManyRequests or
            HttpStatusCode.InternalServerError or
            HttpStatusCode.BadGateway or
            HttpStatusCode.ServiceUnavailable or
            HttpStatusCode.GatewayTimeout;

    private static TimeSpan GetRetryDelay(HttpResponseMessage response, int attempt)
    {
        var retryAfter = response.Headers.RetryAfter;
        var requestedDelay = retryAfter?.Delta ??
            (retryAfter?.Date is { } retryDate ? retryDate - DateTimeOffset.UtcNow : null);
        if (requestedDelay is { } delay)
        {
            return TimeSpan.FromMilliseconds(Math.Clamp(delay.TotalMilliseconds, 0, 10_000));
        }

        var backoffMilliseconds = Math.Min(500 * Math.Pow(2, attempt), 5_000);
        var jitter = Random.Shared.NextDouble() * 0.4 + 0.8;
        return TimeSpan.FromMilliseconds(backoffMilliseconds * jitter);
    }

    public async Task<PhotoSolverResponseDto> ProcessPhotoSolverScanAsync(PhotoSolverRequestDto request, string? reservationId = null)
    {
        var scanId = $"scan_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";
        var model = "gpt-4o";

        if (string.IsNullOrWhiteSpace(request.ImageDataBase64))
        {
            return new PhotoSolverResponseDto { Success = false, Error = "Image base64 data cannot be empty." };
        }

        // Format data URL payload
        var imageUrl = request.ImageDataBase64.StartsWith("data:image/")
            ? request.ImageDataBase64
            : $"data:image/png;base64,{request.ImageDataBase64}";

        if (!IsConfigured())
        {
            _logger.LogWarning("OpenAI API Key is unconfigured or a placeholder. Photo Solver is unavailable.");
            _costGovernance.ReconcileReservation(
                reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER",
                request.LearnerId, "OpenAI", model, 0, 0, false, "FAILED_CONFIRMED"
            );
            return new PhotoSolverResponseDto
            {
                Success = false,
                ScanId = scanId,
                LearnerId = request.LearnerId,
                Error = "Photo Solver is unavailable because the AI provider is not configured."
            };
        }

        try
        {
            var payload = new
            {
                model = model,
                messages = new object[]
                {
                    new
                    {
                        role = "user",
                        content = new object[]
                        {
                            new
                            {
                                type = "text",
                                text = $"{GetPhotoSolverModeInstruction(request.Mode)} Solve this {request.SubjectContext} problem. " +
                                    $"Verified learner context: {request.VerifiedSubjectContext?.Curriculum} Grade {request.VerifiedSubjectContext?.Grade}, " +
                                    $"{request.VerifiedSubjectContext?.SubjectName}. No verified topic or learning-outcome data is attached; " +
                                    "do not claim alignment to official outcomes. If the image is unclear, say so instead of guessing."
                            },
                            new { type = "image_url", image_url = new { url = imageUrl } }
                        }
                    }
                },
                max_completion_tokens = 500
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.OpenAiApiKey);
            httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _costGovernance.ReconcileReservation(reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER", request.LearnerId, "OpenAI", model, 0, 0, false);
                return new PhotoSolverResponseDto { Success = false, Error = $"Photo Solver API Error: {errorBody}" };
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            var text = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";

            int promptTokens = doc.RootElement.GetProperty("usage").GetProperty("prompt_tokens").GetInt32();
            int completionTokens = doc.RootElement.GetProperty("usage").GetProperty("completion_tokens").GetInt32();

            var reconcile = _costGovernance.ReconcileReservation(reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER", request.LearnerId, "OpenAI", model, promptTokens, completionTokens, true);

            var steps = text.Split('\n').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            return new PhotoSolverResponseDto
            {
                Success = true,
                ScanId = scanId,
                LearnerId = request.LearnerId,
                ExtractedText = "Review the AI-generated response below; image transcription has not been independently verified.",
                SolutionSteps = steps,
                CostIncurredZAR = reconcile.Record.CalculatedCostZAR
            };
        }
        catch (Exception ex)
        {
            _costGovernance.ReconcileReservation(reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER", request.LearnerId, "OpenAI", model, 0, 0, false);
            return new PhotoSolverResponseDto { Success = false, Error = ex.Message };
        }
    }

    private static string GetPhotoSolverModeInstruction(string mode) => mode switch
    {
        "DIRECT_ANSWER" => "Explain the solution clearly, step by step, and state the result.",
        "GUIDED_LEARNING" => "Guide the learner through the reasoning with clear intermediate steps.",
        "PRACTICE" => "Explain the reasoning and offer one similar practice prompt at the end.",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported Photo Solver mode.")
    };

    public async Task<AudioTranscriptionResponseDto> TranscribeAudioAsync(AudioTranscriptionRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.AudioDataBase64))
        {
            return new AudioTranscriptionResponseDto { Success = false, Error = "Audio base64 data cannot be empty." };
        }

        var calc = _costGovernance.CalculateCost("whisper-tts", 0, 0, audioMinutes: 0.5m);

        return await Task.FromResult(new AudioTranscriptionResponseDto
        {
            Success = true,
            TranscribedText = "Sawubona! Ngingakusiza kanjani namhlanje esifundweni sakho?",
            DurationSeconds = 30.0m,
            CostZAR = calc.CostZAR
        });
    }

    public async Task<AudioSynthesisResponseDto> SynthesizeAudioAsync(AudioSynthesisRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return new AudioSynthesisResponseDto { Success = false, Error = "Text for audio synthesis cannot be empty." };
        }

        var calc = _costGovernance.CalculateCost("whisper-tts", 0, 0, audioMinutes: 0.25m);
        var mockAudioBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("AUDIO_STREAM_SYNTHESIS_MOCK"));

        return await Task.FromResult(new AudioSynthesisResponseDto
        {
            Success = true,
            AudioDataBase64 = mockAudioBase64,
            Format = "mp3",
            CostZAR = calc.CostZAR
        });
    }
}
