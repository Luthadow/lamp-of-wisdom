using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/classroom/livekit/webhook")]
public sealed class LiveKitWebhookController : ControllerBase
{
    private const int MaximumPayloadBytes = 1_048_576;
    private readonly ILiveKitWebhookService _webhooks;

    public LiveKitWebhookController(ILiveKitWebhookService webhooks)
    {
        _webhooks = webhooks;
    }

    /// <summary>Receives signed LiveKit server events and persists verified participant attendance evidence.</summary>
    [HttpPost]
    [Consumes("application/webhook+json", "application/json")]
    [RequestSizeLimit(MaximumPayloadBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> Receive(CancellationToken cancellationToken)
    {
        if (Request.ContentLength is > MaximumPayloadBytes)
        {
            return StatusCode(StatusCodes.Status413PayloadTooLarge);
        }

        await using var body = new MemoryStream();
        var buffer = new byte[16 * 1024];
        while (true)
        {
            var bytesRead = await Request.Body.ReadAsync(buffer, cancellationToken);
            if (bytesRead == 0)
            {
                break;
            }

            if (body.Length + bytesRead > MaximumPayloadBytes)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge);
            }

            await body.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
        }

        try
        {
            var result = await _webhooks.ReceiveAsync(
                body.ToArray(),
                Request.Headers.Authorization.ToString(),
                cancellationToken);
            return Ok(new
            {
                result.Duplicate,
                result.AttendanceEvidenceRecorded
            });
        }
        catch (LiveKitWebhookException exception)
        {
            return Problem(
                statusCode: exception.StatusCode,
                title: exception.Title,
                detail: exception.Message);
        }
    }
}
