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
            var payload = new
            {
                model = targetModel,
                messages = new[]
                {
                    new { role = "system", content = "You are Professor Sarah, an encouraging, patient educational AI tutor for South African learners. Keep answers concise." },
                    new { role = "user", content = request.Prompt }
                },
                max_completion_tokens = request.MaxTokens
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.OpenAiApiKey);
            if (!string.IsNullOrWhiteSpace(_options.OpenAiOrganizationId))
            {
                httpRequest.Headers.Add("OpenAI-Organization", _options.OpenAiOrganizationId);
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
}
