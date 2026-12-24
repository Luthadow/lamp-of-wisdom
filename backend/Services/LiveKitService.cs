using System.Net.Http.Headers;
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
    private readonly HttpClient _httpClient;
    private bool SupportsServerTokenRevocation =>
        _options.Url.Contains("livekit.cloud", StringComparison.OrdinalIgnoreCase);

    public LiveKitService(
        IOptions<LiveKitOptions> options,
        ILogger<LiveKitService> logger,
        HttpClient? httpClient = null)
    {
        _options = options.Value;
        _logger = logger;
        _httpClient = httpClient ?? SharedHttpClient.Instance;
    }

    private static class SharedHttpClient
    {
        public static readonly HttpClient Instance = new()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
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
        if (string.IsNullOrWhiteSpace(roomName) ||
            string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(userName))
        {
            return new LiveKitAdmissionResult
            {
                Success = false,
                Error = "Room name, participant identity, and participant name are required."
            };
        }
        if (!_options.CanIssueParticipantTokens ||
            _options.ParticipantTokenLifetimeMinutes is < 1 or > 5)
        {
            return new LiveKitAdmissionResult
            {
                Success = false,
                Error = "LiveKit participant token configuration is incomplete or unsafe."
            };
        }

        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var expiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(_options.ParticipantTokenLifetimeMinutes);
        var expiresAtEpoch = expiresAtUtc.ToUnixTimeSeconds();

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
            canPublishData = isPublisher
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

    public bool VerifyWebhookSignature(ReadOnlySpan<byte> rawBody, string authorizationHeader)
    {
        if (!_options.CanIssueParticipantTokens || rawBody.IsEmpty ||
            string.IsNullOrWhiteSpace(authorizationHeader))
        {
            return false;
        }

        var token = authorizationHeader.Trim();
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            token = token["Bearer ".Length..].Trim();
        }

        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return false;
        }

        try
        {
            using var header = JsonDocument.Parse(Base64UrlDecode(parts[0]));
            if (!header.RootElement.TryGetProperty("alg", out var algorithm) ||
                algorithm.GetString() != "HS256")
            {
                return false;
            }

            var signingInput = Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}");
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_options.ApiSecret));
            var expectedSignature = hmac.ComputeHash(signingInput);
            var providedSignature = Base64UrlDecode(parts[2]);
            if (!CryptographicOperations.FixedTimeEquals(expectedSignature, providedSignature))
            {
                return false;
            }

            using var payload = JsonDocument.Parse(Base64UrlDecode(parts[1]));
            var claims = payload.RootElement;
            if (!claims.TryGetProperty("iss", out var issuer) ||
                !string.Equals(issuer.GetString(), _options.ApiKey, StringComparison.Ordinal) ||
                !claims.TryGetProperty("exp", out var expiration) ||
                !expiration.TryGetInt64(out var expirationEpoch) ||
                expirationEpoch < DateTimeOffset.UtcNow.AddSeconds(-30).ToUnixTimeSeconds())
            {
                return false;
            }

            if (claims.TryGetProperty("nbf", out var notBefore) &&
                (!notBefore.TryGetInt64(out var notBeforeEpoch) ||
                 notBeforeEpoch > DateTimeOffset.UtcNow.AddSeconds(30).ToUnixTimeSeconds()))
            {
                return false;
            }

            if (!claims.TryGetProperty("sha256", out var payloadHash))
            {
                return false;
            }

            var providedHash = Convert.FromHexString(payloadHash.GetString() ?? string.Empty);
            var expectedHash = SHA256.HashData(rawBody);
            return providedHash.Length == expectedHash.Length &&
                   CryptographicOperations.FixedTimeEquals(expectedHash, providedHash);
        }
        catch (Exception exception) when (
            exception is FormatException or JsonException or InvalidOperationException or ArgumentException)
        {
            return false;
        }
    }

    public Task<LiveKitOperationResult> RevokeParticipantTokenAsync(
        string roomName,
        string participantIdentity,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roomName);
        ArgumentException.ThrowIfNullOrWhiteSpace(participantIdentity);
        if (!_options.CanIssueParticipantTokens)
        {
            return Task.FromResult(new LiveKitOperationResult(
                false,
                false,
                "LiveKit server credentials are unavailable."));
        }

        var body = JsonSerializer.Serialize(new
        {
            room = roomName,
            identity = participantIdentity,
            revoke_token_ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        });
        return SendRoomServiceRequestAsync(
            "RemoveParticipant",
            body,
            allowNotFound: true,
            cancellationToken);
    }

    public Task<LiveKitOperationResult> CreateRoomAsync(
        string roomName,
        int maxParticipants,
        int emptyTimeoutSeconds,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roomName);
        if (maxParticipants < 1 || emptyTimeoutSeconds < 1)
        {
            throw new ArgumentOutOfRangeException(
                maxParticipants < 1 ? nameof(maxParticipants) : nameof(emptyTimeoutSeconds));
        }
        if (!_options.CanIssueParticipantTokens)
        {
            return Task.FromResult(new LiveKitOperationResult(
                false,
                false,
                "LiveKit server credentials are unavailable."));
        }

        return SendRoomServiceRequestAsync(
            "CreateRoom",
            JsonSerializer.Serialize(new
            {
                name = roomName,
                max_participants = maxParticipants,
                empty_timeout = emptyTimeoutSeconds
            }),
            allowNotFound: false,
            cancellationToken,
            allowAlreadyExists: true);
    }

    public async Task<LiveKitRoomQueryResult> GetRoomAsync(
        string roomName,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roomName);
        if (!_options.CanIssueParticipantTokens)
        {
            return new LiveKitRoomQueryResult(false, null, "LiveKit server credentials are unavailable.");
        }

        try
        {
            using var response = await SendRoomQueryAsync(
                "ListRooms",
                JsonSerializer.Serialize(new { names = new[] { roomName } }),
                new { roomList = true },
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "LiveKit room lookup failed with HTTP {StatusCode}.",
                    (int)response.StatusCode);
                return new LiveKitRoomQueryResult(
                    false,
                    null,
                    $"LiveKit returned HTTP {(int)response.StatusCode} while looking up the room.");
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            if (!document.RootElement.TryGetProperty("rooms", out var rooms) ||
                rooms.ValueKind != JsonValueKind.Array)
            {
                return new LiveKitRoomQueryResult(false, null, "LiveKit returned an invalid room list.");
            }

            foreach (var room in rooms.EnumerateArray())
            {
                if (!room.TryGetProperty("name", out var name) ||
                    !string.Equals(name.GetString(), roomName, StringComparison.Ordinal))
                {
                    continue;
                }

                return new LiveKitRoomQueryResult(
                    true,
                    new LiveKitRoomSnapshot(
                        roomName,
                        ReadOptionalString(room, "sid"),
                        ReadOptionalInt32(room, "maxParticipants"),
                        ReadOptionalInt32(room, "numParticipants")),
                    "LiveKit room found.");
            }

            return new LiveKitRoomQueryResult(true, null, "LiveKit room does not exist.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(
                "LiveKit room lookup failed with {ExceptionType}.",
                exception.GetType().Name);
            return new LiveKitRoomQueryResult(false, null, "LiveKit room lookup failed.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("LiveKit room lookup timed out.");
            return new LiveKitRoomQueryResult(false, null, "LiveKit room lookup timed out.");
        }
        catch (JsonException)
        {
            return new LiveKitRoomQueryResult(false, null, "LiveKit returned malformed room data.");
        }
    }

    public async Task<LiveKitParticipantListResult> ListParticipantsAsync(
        string roomName,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roomName);
        if (!_options.CanIssueParticipantTokens)
        {
            return new LiveKitParticipantListResult(
                false,
                Array.Empty<LiveKitParticipantSnapshot>(),
                "LiveKit server credentials are unavailable.");
        }

        try
        {
            using var response = await SendRoomQueryAsync(
                "ListParticipants",
                JsonSerializer.Serialize(new { room = roomName }),
                new { roomAdmin = true },
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "LiveKit participant lookup failed with HTTP {StatusCode}.",
                    (int)response.StatusCode);
                return new LiveKitParticipantListResult(
                    false,
                    Array.Empty<LiveKitParticipantSnapshot>(),
                    $"LiveKit returned HTTP {(int)response.StatusCode} while listing participants.");
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            if (!document.RootElement.TryGetProperty("participants", out var participants) ||
                participants.ValueKind != JsonValueKind.Array)
            {
                return new LiveKitParticipantListResult(
                    false,
                    Array.Empty<LiveKitParticipantSnapshot>(),
                    "LiveKit returned an invalid participant list.");
            }

            var snapshot = participants.EnumerateArray()
                .Select(item => new LiveKitParticipantSnapshot(
                    ReadOptionalString(item, "identity") ?? string.Empty,
                    ReadOptionalString(item, "sid")))
                .Where(item => !string.IsNullOrWhiteSpace(item.Identity))
                .ToArray();
            if (snapshot.Length != participants.GetArrayLength())
            {
                return new LiveKitParticipantListResult(
                    false,
                    Array.Empty<LiveKitParticipantSnapshot>(),
                    "LiveKit returned a participant without an identity.");
            }

            return new LiveKitParticipantListResult(true, snapshot, "LiveKit participants listed.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(
                "LiveKit participant lookup failed with {ExceptionType}.",
                exception.GetType().Name);
            return new LiveKitParticipantListResult(
                false,
                Array.Empty<LiveKitParticipantSnapshot>(),
                "LiveKit participant lookup failed.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("LiveKit participant lookup timed out.");
            return new LiveKitParticipantListResult(
                false,
                Array.Empty<LiveKitParticipantSnapshot>(),
                "LiveKit participant lookup timed out.");
        }
        catch (JsonException)
        {
            return new LiveKitParticipantListResult(
                false,
                Array.Empty<LiveKitParticipantSnapshot>(),
                "LiveKit returned malformed participant data.");
        }
    }

    public Task<LiveKitOperationResult> CloseRoomAsync(string roomName, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roomName);
        if (!_options.CanIssueParticipantTokens)
        {
            return Task.FromResult(new LiveKitOperationResult(
                false,
                false,
                "LiveKit server credentials are unavailable."));
        }

        return SendRoomServiceRequestAsync(
            "DeleteRoom",
            JsonSerializer.Serialize(new { room = roomName }),
            allowNotFound: true,
            cancellationToken);
    }

    public async Task<(bool Success, string Details)> TestLiveKitCloudServerConnectivityAsync()
    {
        try
        {
            var httpUrl = GetHttpBaseUrl();
            var endpoint = $"{httpUrl.TrimEnd('/')}/twirp/livekit.RoomService/ListRooms";

            var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var adminJwt = GenerateServerToken(new { roomAdmin = true, roomList = true, roomCreate = true }, nowEpoch);

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminJwt);
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                return (true, $"LiveKit Cloud server HTTP 200 OK. Authenticated with API key. Response: {responseBody.Trim()}");
            }

            return (false, $"LiveKit Cloud server responded with HTTP {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, $"LiveKit Cloud connectivity test error: {ex.Message}");
        }
    }

    private async Task<LiveKitOperationResult> SendRoomServiceRequestAsync(
        string method,
        string body,
        bool allowNotFound,
        CancellationToken cancellationToken,
        bool allowAlreadyExists = false)
    {
        try
        {
            var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var endpoint = $"{GetHttpBaseUrl().TrimEnd('/')}/twirp/livekit.RoomService/{method}";
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                GenerateServerToken(
                    method == "CreateRoom"
                        ? new { roomCreate = true }
                        : new { roomAdmin = true, roomCreate = true },
                    nowEpoch));
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode ||
                (allowNotFound && await IsExpectedNotFoundAsync(response, method, cancellationToken)) ||
                (allowAlreadyExists && await IsExpectedAlreadyExistsAsync(response, cancellationToken)))
            {
                return new LiveKitOperationResult(
                    true,
                    method == "RemoveParticipant" && SupportsServerTokenRevocation,
                    "LiveKit operation completed.");
            }

            _logger.LogWarning(
                "LiveKit room-service operation {Method} failed with HTTP {StatusCode}.",
                method,
                (int)response.StatusCode);
            return new LiveKitOperationResult(
                false,
                false,
                $"LiveKit returned HTTP {(int)response.StatusCode}.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(
                "LiveKit room-service operation {Method} failed with {ExceptionType}.",
                method,
                exception.GetType().Name);
            return new LiveKitOperationResult(false, false, "LiveKit room-service request failed.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("LiveKit room-service operation {Method} timed out.", method);
            return new LiveKitOperationResult(false, false, "LiveKit room-service request timed out.");
        }
    }

    private async Task<HttpResponseMessage> SendRoomQueryAsync(
        string method,
        string body,
        object videoGrant,
        CancellationToken cancellationToken)
    {
        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var endpoint = $"{GetHttpBaseUrl().TrimEnd('/')}/twirp/livekit.RoomService/{method}";
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            GenerateServerToken(videoGrant, nowEpoch));
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    private static string? ReadOptionalString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static int ReadOptionalInt32(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out var result)
            ? result
            : 0;

    private static async Task<bool> IsExpectedAlreadyExistsAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode != System.Net.HttpStatusCode.Conflict)
        {
            return false;
        }

        try
        {
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            return body.RootElement.TryGetProperty("code", out var code) &&
                   string.Equals(code.GetString(), "already_exists", StringComparison.Ordinal);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static async Task<bool> IsExpectedNotFoundAsync(
        HttpResponseMessage response,
        string method,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode != System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }

        try
        {
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            if (!body.RootElement.TryGetProperty("code", out var code) ||
                !string.Equals(code.GetString(), "not_found", StringComparison.Ordinal))
            {
                return false;
            }

            var expectedMessage = method == "RemoveParticipant"
                ? "participant does not exist"
                : "room does not exist";
            return body.RootElement.TryGetProperty("msg", out var message) &&
                   message.ValueKind == JsonValueKind.String &&
                   (message.GetString() ?? string.Empty).Contains(expectedMessage, StringComparison.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private string GetHttpBaseUrl()
    {
        var url = new Uri(_options.Url);
        var builder = new UriBuilder(url)
        {
            Scheme = url.Scheme == "wss" ? "https" : "http",
            Port = url.IsDefaultPort ? -1 : url.Port
        };
        return builder.Uri.GetLeftPart(UriPartial.Authority);
    }

    private string GenerateServerToken(object videoGrant, long nowEpoch)
    {
        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(new { alg = "HS256", typ = "JWT" })));
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
        {
            iss = _options.ApiKey,
            nbf = nowEpoch,
            exp = nowEpoch + 600,
            video = videoGrant
        })));
        var rawTokenData = $"{headerBase64}.{payloadBase64}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_options.ApiSecret));
        return $"{rawTokenData}.{Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(rawTokenData)))}";
    }

    private static string Base64UrlEncode(byte[] input)
    {
        var base64 = Convert.ToBase64String(input);
        return base64.Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + ((4 - base64.Length % 4) % 4), '=');
        return Convert.FromBase64String(base64);
    }
}
