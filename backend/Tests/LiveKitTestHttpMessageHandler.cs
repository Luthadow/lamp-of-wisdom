using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace LampOfWisdom.Backend.Tests;

internal sealed class LiveKitTestHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage?>? _respond;
    private readonly ConcurrentDictionary<string, int> _rooms = new(StringComparer.Ordinal);

    public LiveKitTestHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage?>? respond = null)
    {
        _respond = respond;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (_respond?.Invoke(request) is { } response)
        {
            return response;
        }

        var method = request.RequestUri?.Segments.LastOrDefault();
        var payload = request.Content is null
            ? default
            : JsonDocument.Parse(await request.Content.ReadAsStringAsync(cancellationToken));
        using (payload)
        {
            var root = payload?.RootElement ?? default;
            switch (method)
            {
                case "CreateRoom":
                    if (root.TryGetProperty("name", out var name) &&
                        name.GetString() is { Length: > 0 } roomName)
                    {
                        var maxParticipants = root.TryGetProperty("max_participants", out var maximum)
                            ? maximum.GetInt32()
                            : 0;
                        if (!_rooms.TryAdd(roomName, maxParticipants))
                        {
                            return new HttpResponseMessage(HttpStatusCode.Conflict)
                            {
                                Content = new StringContent("{\"code\":\"already_exists\"}")
                            };
                        }
                    }
                    return new HttpResponseMessage(HttpStatusCode.OK);
                case "ListRooms":
                    var requestedRooms = root.TryGetProperty("names", out var names) &&
                                         names.ValueKind == JsonValueKind.Array
                        ? names.EnumerateArray()
                            .Where(item => item.ValueKind == JsonValueKind.String)
                            .Select(item => item.GetString()!)
                            .ToHashSet(StringComparer.Ordinal)
                        : new HashSet<string>(StringComparer.Ordinal);
                    var rooms = _rooms
                        .Where(room => requestedRooms.Contains(room.Key))
                        .Select(room => new
                        {
                            name = room.Key,
                            sid = $"sid-{room.Key}",
                            maxParticipants = room.Value,
                            numParticipants = 0
                        });
                    return JsonResponse(JsonSerializer.Serialize(new { rooms }));
                case "ListParticipants":
                    return JsonResponse("{\"participants\":[]}");
                case "DeleteRoom":
                    if (root.TryGetProperty("room", out var room))
                    {
                        _rooms.TryRemove(room.GetString() ?? string.Empty, out _);
                    }
                    return new HttpResponseMessage(HttpStatusCode.OK);
                default:
                    return new HttpResponseMessage(HttpStatusCode.OK);
            }
        }
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };
}
