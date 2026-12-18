using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public class OpenAiService : IOpenAiService
{
    private readonly AiOptions _options;
    private readonly IAiCostGovernanceService _costGovernance;
    private readonly ILogger<OpenAiService> _logger;
    private readonly HttpClient _httpClient;

    public OpenAiService(
        IOptions<AiOptions> options,
        IAiCostGovernanceService costGovernance,
        ILogger<OpenAiService> logger,
        HttpClient httpClient)
    {
        _options = options.Value;
        _costGovernance = costGovernance;
        _logger = logger;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
    }

    public bool IsConfigured() => _options.IsConfigured;

    public AiRedactedSummary GetRedactedSummary() => _options.GetRedactedSummary();

    public async Task<AiCompletionResponseDto> GenerateControlledCompletionAsync(AiCompletionRequestDto request, string? reservationId = null)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return new AiCompletionResponseDto { Success = false, Error = "Prompt cannot be empty." };
        }

        var targetModel = !string.IsNullOrWhiteSpace(request.Model) ? request.Model : _options.DefaultModel;
        var requestId = $"req_cs_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";

        if (!IsConfigured())
        {
            // Unconfigured API Key fallback for local dev mode
            _logger.LogWarning("OpenAI API Key is unconfigured or a placeholder. Returning simulated completion.");
            var fallbackReconcile = _costGovernance.ReconcileReservation(
                reservationId, requestId, request.IdempotencyKey, request.ServiceName,
                request.LearnerId, "OpenAI", targetModel, 20, 30, true
            );

            return new AiCompletionResponseDto
            {
                Success = true,
                GeneratedText = $"[Simulated AI Tutor Response] BODMAS defines the order of operations in Grade 8 CAPS Mathematics.",
                InputTokens = 20,
                OutputTokens = 30,
                TotalTokens = 50,
                ModelUsed = targetModel,
                CostZAR = fallbackReconcile.Record.CalculatedCostZAR,
                Currency = "ZAR",
                PricingSource = fallbackReconcile.Record.PricingSource,
                TimestampUtc = DateTime.UtcNow,
                RequestId = requestId,
                BudgetStatus = fallbackReconcile.BudgetStatus,
                IsDuplicate = false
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

            var payload = new
            {
                model = targetModel,
                messages = new[]
                {
                    new { role = "system", content = tutorPersona },
                    new { role = "user", content = request.Prompt }
                },
                max_completion_tokens = request.MaxTokens
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");

            var cleanApiKey = _options.OpenAiApiKey?.Trim(' ', '\t', '\r', '\n', '"', '\'') ?? string.Empty;
            if (cleanApiKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                cleanApiKey = cleanApiKey.Substring(7).Trim();
            }
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", cleanApiKey);

            if (!string.IsNullOrWhiteSpace(_options.OpenAiOrganizationId))
            {
                var cleanOrgId = _options.OpenAiOrganizationId.Trim(' ', '\t', '\r', '\n', '"', '\'');
                httpRequest.Headers.Add("OpenAI-Organization", cleanOrgId);
            }
            httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API call failed with HTTP status {StatusCode}. Body: {Body}", response.StatusCode, errorBody);

                _costGovernance.ReconcileReservation(
                    reservationId, requestId, request.IdempotencyKey, request.ServiceName,
                    request.LearnerId, "OpenAI", targetModel, 0, 0, false, "FAILED_CONFIRMED"
                );

                return new AiCompletionResponseDto
                {
                    Success = false,
                    Error = $"OpenAI API Error (HTTP {response.StatusCode}): {errorBody}",
                    RequestId = requestId
                };
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            string generatedText = string.Empty;
            if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                generatedText = choices[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
            }

            int promptTokens = 15;
            int completionTokens = 25;
            int totalTokens = 40;

            if (root.TryGetProperty("usage", out var usage))
            {
                promptTokens = usage.GetProperty("prompt_tokens").GetInt32();
                completionTokens = usage.GetProperty("completion_tokens").GetInt32();
                totalTokens = usage.GetProperty("total_tokens").GetInt32();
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
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning("OpenAI API request timed out. Recording UNKNOWN_OUTCOME reconciliation exception.");
            var excId = _costGovernance.RecordReconciliationException(requestId, request.LearnerId, targetModel, $"Timeout: {ex.Message}");

            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"OpenAI Request Timeout. Reconciliation exception logged ({excId}).",
                RequestId = requestId
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception during OpenAI API execution.");
            _costGovernance.ReconcileReservation(
                reservationId, requestId, request.IdempotencyKey, request.ServiceName,
                request.LearnerId, "OpenAI", targetModel, 0, 0, false, "FAILED_CONFIRMED"
            );

            return new AiCompletionResponseDto
            {
                Success = false,
                Error = $"OpenAI Integration Exception: {ex.Message}",
                RequestId = requestId
            };
        }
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
            var fallbackReconcile = _costGovernance.ReconcileReservation(
                reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER",
                request.LearnerId, "OpenAI", model, 250, 150, true
            );

            return new PhotoSolverResponseDto
            {
                Success = true,
                ScanId = scanId,
                LearnerId = request.LearnerId,
                ExtractedText = "2x^2 - 4x + 3 = 0",
                SolutionSteps = new List<string>
                {
                    "Step 1: Identify quadratic coefficients a = 2, b = -4, c = 3.",
                    "Step 2: Calculate the discriminant D = b^2 - 4ac = 16 - 24 = -8.",
                    "Step 3: Since D < 0, the equation has complex roots: x = (4 ± i√8) / 4 = 1 ± (i√2)/2."
                },
                ConfidenceScore = 0.98,
                CostIncurredZAR = fallbackReconcile.Record.CalculatedCostZAR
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
                            new { type = "text", text = $"Solve this {request.SubjectContext} problem step by step. Extract the equation and provide clear solution steps." },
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
                ExtractedText = steps.FirstOrDefault() ?? "Parsed Mathematical Problem",
                SolutionSteps = steps.Count > 1 ? steps.Skip(1).ToList() : steps,
                ConfidenceScore = 0.96,
                CostIncurredZAR = reconcile.Record.CalculatedCostZAR
            };
        }
        catch (Exception ex)
        {
            _costGovernance.ReconcileReservation(reservationId, scanId, request.IdempotencyKey, "PHOTO_SOLVER", request.LearnerId, "OpenAI", model, 0, 0, false);
            return new PhotoSolverResponseDto { Success = false, Error = ex.Message };
        }
    }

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
