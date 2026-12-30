using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace LampOfWisdom.Backend.Tests;

public class LiveKitIntegrationTests
{
    private static LiveKitService CreateService(
        string apiKey = "test-livekit-key",
        string apiSecret = "test-livekit-secret-with-at-least-32-characters",
        string url = "ws://localhost:7880",
        HttpClient? httpClient = null)
    {
        var options = Microsoft.Extensions.Options.Options.Create(new LiveKitOptions
        {
            ApiKey = apiKey,
            ApiSecret = apiSecret,
            Url = url
        });

        return new LiveKitService(options, NullLogger<LiveKitService>.Instance, httpClient);
    }

    public static void RunAllTests()
    {
        Console.WriteLine("=========================================================================");
        Console.WriteLine("Lamp of Wisdom™ — ASP.NET Core 10 LiveKit C# Integration Test Suite");
        Console.WriteLine("=========================================================================");

        int passedCount = 0;
        int failedCount = 0;

        void Assert(string testName, bool condition, string message)
        {
            if (condition)
            {
                Console.WriteLine($"[PASS] {testName}: {message}");
                passedCount++;
            }
            else
            {
                Console.WriteLine($"[FAIL] {testName}: {message}");
                failedCount++;
            }
        }

        // Test 1: Strongly Typed Configuration Loading
        var service1 = CreateService();
        var summary1 = service1.GetRedactedSummary();
        Assert("Test 01", summary1.IsValid && !summary1.IsCloud, "LiveKitOptions loaded with local ws:// URL.");

        // Test 2: Missing API Key Detection
        var val2 = new LiveKitOptionsValidator().Validate(null, new LiveKitOptions { ApiKey = "", ApiSecret = "s", Url = "ws://localhost:7880" });
        Assert("Test 02", val2.Failed && val2.FailureMessage.Contains("Missing LiveKit API Key"), "Missing API Key caught by options validator.");

        // Test 3: Missing API Secret Detection
        var val3 = new LiveKitOptionsValidator().Validate(null, new LiveKitOptions { ApiKey = "k", ApiSecret = "", Url = "ws://localhost:7880" });
        Assert("Test 03", val3.Failed && val3.FailureMessage.Contains("Missing LiveKit API Secret"), "Missing API Secret caught by options validator.");
        var excessiveTokenLifetime = new LiveKitOptionsValidator().Validate(
            null,
            new LiveKitOptions
            {
                ApiKey = "valid-key",
                ApiSecret = "test-livekit-secret-with-at-least-32-characters",
                ParticipantTokenLifetimeMinutes = 6,
                Url = "ws://localhost:7880"
            });
        Assert(
            "Test 03a",
            excessiveTokenLifetime.Failed,
            "Participant token lifetimes above the five-minute revocation ceiling are rejected.");

        // Test 4: Cloud URL Detection (wss:// format)
        var options4 = new LiveKitOptions { ApiKey = "APIcloud123", ApiSecret = "secret123", Url = "wss://lamp-wisdom.livekit.cloud" };
        Assert("Test 04", options4.IsCloud, "LiveKit Cloud wss:// URL correctly detected (IsCloud = true).");

        // Test 5: Local URL Detection (ws:// format)
        var options5 = new LiveKitOptions { ApiKey = "devkey", ApiSecret = "secret", Url = "ws://localhost:7880" };
        Assert("Test 05", !options5.IsCloud, "Local Docker ws:// URL correctly detected (IsCloud = false).");

        // Test 6: Participant Token Generation & HMAC-SHA256 JWT Structure
        var service6 = CreateService();
        var tokenRes6 = service6.GenerateParticipantToken("room_math_101", "learner_001", "Alice", "learner", false);
        var claims6 = tokenRes6.Token is null ? default : ReadPayload(tokenRes6.Token);
        Assert(
            "Test 06",
            tokenRes6.Success &&
            !string.IsNullOrEmpty(tokenRes6.Token) &&
            service6.VerifyTokenStructure(tokenRes6.Token!) &&
            IsSignatureValid(tokenRes6.Token!, "test-livekit-secret-with-at-least-32-characters") &&
            claims6.GetProperty("iss").GetString() == "test-livekit-key" &&
            claims6.GetProperty("sub").GetString() == "learner_001" &&
            claims6.GetProperty("video").GetProperty("room").GetString() == "room_math_101",
            "Generated a correctly signed JWT with the expected API key, participant identity, and room.");
        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var notBefore = claims6.GetProperty("nbf").GetInt64();
        var expiresAt = claims6.GetProperty("exp").GetInt64();
        Assert(
            "Test 06a",
            notBefore <= nowEpoch && expiresAt > nowEpoch && expiresAt - nowEpoch <= 5 * 60,
            "The default participant token expires within the five-minute revocation window.");

        // Test 7: Learner tokens cannot publish while tutor tokens can publish
        var tutorTokenRes = service6.GenerateParticipantToken("room_math_101", "tutor_001", "Dr. Smith", "tutor", true);
        var learnerTokenRes = service6.GenerateParticipantToken("room_math_101", "learner_002", "Bob", "learner", false);
        var tutorCanPublish = ReadVideoGrant(tutorTokenRes.Token!)?.GetProperty("canPublish").GetBoolean() == true;
        var learnerCannotPublish = ReadVideoGrant(learnerTokenRes.Token!)?.GetProperty("canPublish").GetBoolean() == false;
        var learnerCannotPublishData = ReadVideoGrant(learnerTokenRes.Token!)?.GetProperty("canPublishData").GetBoolean() == false;
        Assert(
            "Test 07",
            tutorTokenRes.Success &&
            learnerTokenRes.Success &&
            tutorCanPublish &&
            learnerCannotPublish &&
            learnerCannotPublishData,
            "Tutor grants permit media publishing while learner grants deny media and data publishing.");

        // Test 8: Secrets Masked in Redacted Summary Output
        var summary9 = service6.GetRedactedSummary();
        var summaryStr = System.Text.Json.JsonSerializer.Serialize(summary9);
        Assert("Test 08", summaryStr.Contains("***REDACTED***") && !summaryStr.Contains("test-livekit-secret"), "LiveKit API Secret masked completely in redacted summary output.");

        // Test 9: Placeholder secrets fail closed
        var unsafeToken = CreateService("devkey", "secret")
            .GenerateParticipantToken("room_math_101", "learner_003", "Charlie", "learner", false);
        Assert("Test 09", !unsafeToken.Success && string.IsNullOrWhiteSpace(unsafeToken.Token), "Placeholder credentials cannot issue participant tokens.");

        var webhookBody = Encoding.UTF8.GetBytes("{\"event\":\"participant_joined\"}");
        var validWebhookAuthorization = CreateWebhookAuthorization(webhookBody);
        var tamperedWebhookBody = Encoding.UTF8.GetBytes("{\"event\":\"participant_left\"}");
        Assert(
            "Test 10",
            service6.VerifyWebhookSignature(webhookBody, validWebhookAuthorization) &&
            !service6.VerifyWebhookSignature(tamperedWebhookBody, validWebhookAuthorization),
            "Webhook verification validates the configured LiveKit signature and the exact raw-body digest.");

        var requests = new List<(string Url, string Authorization, string Body)>();
        using var httpClient = new HttpClient(new LiveKitTestHttpMessageHandler(request =>
        {
            requests.Add((
                request.RequestUri!.AbsoluteUri,
                request.Headers.Authorization!.Parameter!,
                request.Content!.ReadAsStringAsync().GetAwaiter().GetResult()));
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
        }));
        var cloudService = CreateService(url: "wss://integration-test.livekit.cloud", httpClient: httpClient);
        var createResult = cloudService.CreateRoomAsync(
                "authoritative-room",
                21,
                3600,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var removeResult = cloudService.RevokeParticipantTokenAsync(
                "authoritative-room",
                "authoritative-user",
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var closeResult = cloudService.CloseRoomAsync("authoritative-room", CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        using var createBody = System.Text.Json.JsonDocument.Parse(requests[0].Body);
        var createClaims = ReadPayload(requests[0].Authorization);
        using var removeBody = System.Text.Json.JsonDocument.Parse(requests[1].Body);
        var removeAdminClaims = ReadPayload(requests[1].Authorization);
        var revokeTimestamp = removeBody.RootElement.GetProperty("revoke_token_ts").GetInt64();
        Assert(
            "Test 11",
            createResult.Success &&
            requests[0].Url.EndsWith("/CreateRoom", StringComparison.Ordinal) &&
            createBody.RootElement.GetProperty("name").GetString() == "authoritative-room" &&
            createBody.RootElement.GetProperty("max_participants").GetInt32() == 21 &&
            createBody.RootElement.GetProperty("empty_timeout").GetInt32() == 3600 &&
            createClaims.GetProperty("video").GetProperty("roomCreate").GetBoolean() &&
            !createClaims.GetProperty("video").TryGetProperty("roomAdmin", out _) &&
            removeResult.Success &&
            closeResult.Success &&
            requests[1].Url.EndsWith("/RemoveParticipant", StringComparison.Ordinal) &&
            requests[2].Url.EndsWith("/DeleteRoom", StringComparison.Ordinal) &&
            removeBody.RootElement.GetProperty("room").GetString() == "authoritative-room" &&
            removeBody.RootElement.GetProperty("identity").GetString() == "authoritative-user" &&
            Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - revokeTimestamp) <= 1 &&
            removeAdminClaims.GetProperty("video").GetProperty("roomAdmin").GetBoolean() &&
            requests[0].Url.StartsWith("https://integration-test.livekit.cloud/", StringComparison.Ordinal) &&
            IsSignatureValid(requests[0].Authorization, "test-livekit-secret-with-at-least-32-characters") &&
            cloudService.GetRedactedSummary().IsCloud &&
            removeResult.TokenRevocationSupported,
            "Server actions use configured LiveKit credentials, authoritative room/identity, token revocation, and room closure.");
        using var alreadyExistsHttpClient = new HttpClient(new LiveKitTestHttpMessageHandler(_ =>
            new HttpResponseMessage(System.Net.HttpStatusCode.Conflict)
            {
                Content = new StringContent("{\"code\":\"already_exists\"}")
            }));
        var existingRoomResult = CreateService(
                url: "wss://integration-test.livekit.cloud",
                httpClient: alreadyExistsHttpClient)
            .CreateRoomAsync("authoritative-room", 21, 3600, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(
            "Test 11b",
            existingRoomResult.Success,
            "Creating the same authoritative room after a retry treats LiveKit's already-exists response as idempotent success.");
        using var notFoundHttpClient = new HttpClient(new LiveKitTestHttpMessageHandler(_ =>
            new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)
            {
                Content = new StringContent("{\"code\":\"not_found\",\"msg\":\"participant does not exist\"}")
            }));
        var absentParticipantResult = CreateService(
                url: "wss://integration-test.livekit.cloud",
                httpClient: notFoundHttpClient)
            .RevokeParticipantTokenAsync("authoritative-room", "offline-user", CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(
            "Test 11a",
            absentParticipantResult.Success && absentParticipantResult.TokenRevocationSupported,
            "A LiveKit Cloud not-found participant response still completes token revocation for a disconnected participant.");

        // Verify tokens locally using credentials supplied by the running environment.
        var envKey = Environment.GetEnvironmentVariable("LIVEKIT_API_KEY");
        var envSecret = Environment.GetEnvironmentVariable("LIVEKIT_API_SECRET");
        var envUrl = Environment.GetEnvironmentVariable("LIVEKIT_URL");

        if (!string.IsNullOrWhiteSpace(envKey) && !string.IsNullOrWhiteSpace(envSecret) && !string.IsNullOrWhiteSpace(envUrl))
        {
            var configuredService = CreateService(envKey, envSecret, envUrl);
            var configuredToken = configuredService.GenerateParticipantToken(
                "configured-room",
                "configured-participant",
                "Configured Participant",
                "learner",
                false);
            var configuredTokenIsValid =
                configuredToken.Success &&
                !string.IsNullOrWhiteSpace(configuredToken.Token) &&
                IsSignatureValid(configuredToken.Token, envSecret) &&
                ReadPayload(configuredToken.Token).GetProperty("iss").GetString() == envKey;
            Assert(
                "Test 12",
                configuredTokenIsValid,
                "The configured API key and secret locally produce a correctly signed participant token.");

            if (Uri.TryCreate(envUrl, UriKind.Absolute, out var liveKitUri) && liveKitUri.IsLoopback)
            {
                var connectivity = configuredService.TestLiveKitCloudServerConnectivityAsync()
                    .GetAwaiter()
                    .GetResult();
                Assert(
                    "Test 13",
                    connectivity.Success,
                    "The configured credentials authenticate against the local LiveKit server API.");
            }
            else
            {
                Console.WriteLine("[SKIP] Test 13: LiveKit API connectivity is restricted to loopback URLs.");
            }
        }
        else
        {
            Console.WriteLine("[SKIP] Test 12: Configured LiveKit credentials are not available in the test process.");
            Console.WriteLine("[SKIP] Test 13: Local LiveKit API connectivity requires configured credentials.");
        }

        Console.WriteLine("=========================================================================");
        Console.WriteLine($"Summary: Total Tests: {passedCount + failedCount} | Passed: {passedCount} | Failed: {failedCount}");
        Console.WriteLine("=========================================================================");

        if (failedCount > 0)
        {
            throw new Exception($"LiveKit integration test suite failed with {failedCount} failures.");
        }
    }

    private static System.Text.Json.JsonElement? ReadVideoGrant(string token)
    {
        return ReadPayload(token).GetProperty("video").Clone();
    }

    private static System.Text.Json.JsonElement ReadPayload(string token)
    {
        var payload = token.Split('.')[1];
        var json = Convert.FromBase64String(
            payload.Replace('-', '+').Replace('_', '/') + new string('=', (4 - payload.Length % 4) % 4));
        using var document = System.Text.Json.JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static bool IsSignatureValid(string token, string secret)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return false;
        }

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var expected = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{parts[0]}.{parts[1]}"));
        var actual = Convert.FromBase64String(
            parts[2].Replace('-', '+').Replace('_', '/') + new string('=', (4 - parts[2].Length % 4) % 4));
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static string CreateWebhookAuthorization(byte[] body)
    {
        var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var payload = Base64UrlEncode(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = "test-livekit-key",
            nbf = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds(),
            sha256 = Convert.ToHexString(SHA256.HashData(body)).ToLowerInvariant()
        }));
        var signingInput = $"{header}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes("test-livekit-secret-with-at-least-32-characters"));
        return $"Bearer {signingInput}.{Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)))}";
    }

    private static string Base64UrlEncode(byte[] input) =>
        Convert.ToBase64String(input).Replace('+', '-').Replace('/', '_').TrimEnd('=');
}
