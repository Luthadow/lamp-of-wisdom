using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public class LiveKitService : ILiveKitService
{
    private readonly LiveKitOptions _options;
    private readonly ILogger<LiveKitService> _logger;

    public LiveKitService(IOptions<LiveKitOptions> options, ILogger<LiveKitService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public LiveKitRedactedSummary GetRedactedSummary()
    {
        return _options.GetRedactedSummary();
    }

    public LiveKitAdmissionResult GenerateParticipantToken(
        string roomName,
        string userId,
        string userName,
        string role,
        bool isPublisher)
    {
        if (string.IsNullOrWhiteSpace(roomName) || string.IsNullOrWhiteSpace(userId))
        {
            return new LiveKitAdmissionResult
            {
                Success = false,
                Error = "Invalid room name or user identity."
            };
        }

        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var expiresAtEpoch = nowEpoch + 7200; // 2 hours expiry
        var expiresAtUtc = DateTime.UtcNow.AddHours(2);

        // Standard LiveKit JWT Header
        var headerObj = new { alg = "HS256", typ = "JWT" };
        var headerJson = JsonSerializer.Serialize(headerObj);
        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));

        // Standard LiveKit JWT Payload Grant
        var videoGrant = new
        {
            room = roomName,
            roomJoin = true,
            canPublish = isPublisher,
            canSubscribe = true,
            canPublishData = true,
            recorder = string.Equals(role, "tutor", StringComparison.OrdinalIgnoreCase)
        };

        var payloadObj = new
        {
            iss = _options.ApiKey,
            sub = userId,
            name = userName,
            video = videoGrant,
            nbf = nowEpoch,
            exp = expiresAtEpoch
        };

        var payloadJson = JsonSerializer.Serialize(payloadObj);
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        // Compute HMAC-SHA256 Signature using ApiSecret
        var rawTokenData = $"{headerBase64}.{payloadBase64}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_options.ApiSecret));
        var signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawTokenData));
        var signatureBase64 = Base64UrlEncode(signatureBytes);

        var jwtToken = $"{rawTokenData}.{signatureBase64}";

        return new LiveKitAdmissionResult
        {
            Success = true,
            Token = jwtToken,
            WsUrl = _options.Url,
            RoomName = roomName,
            Role = role,
            ExpiresAtUtc = expiresAtUtc,
            Error = null
        };
    }

    public bool VerifyTokenStructure(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var parts = token.Split('.');
        return parts.Length == 3 && !string.IsNullOrWhiteSpace(parts[0]) && !string.IsNullOrWhiteSpace(parts[1]) && !string.IsNullOrWhiteSpace(parts[2]);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        var base64 = Convert.ToBase64String(input);
        return base64.Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}
