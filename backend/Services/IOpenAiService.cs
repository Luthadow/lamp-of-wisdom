using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IOpenAiService
{
    AiRedactedSummary GetRedactedSummary();
    Task<AiCompletionResponseDto> GenerateControlledCompletionAsync(
        AiCompletionRequestDto request,
        string? reservationId = null,
        CancellationToken cancellationToken = default);
    Task<PhotoSolverResponseDto> ProcessPhotoSolverScanAsync(PhotoSolverRequestDto request, string? reservationId = null);
    Task<AudioTranscriptionResponseDto> TranscribeAudioAsync(AudioTranscriptionRequestDto request);
    Task<AudioSynthesisResponseDto> SynthesizeAudioAsync(AudioSynthesisRequestDto request);
    bool IsConfigured();
}
