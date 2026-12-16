using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IOpenAiService
{
    AiRedactedSummary GetRedactedSummary();
    Task<AiCompletionResponseDto> GenerateControlledCompletionAsync(AiCompletionRequestDto request, string? reservationId = null);
    bool IsConfigured();
}
