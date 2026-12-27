using Npgsql;

namespace LampOfWisdom.Backend.Middleware;

public sealed class ApiExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionHandlingMiddleware> _logger;

    public ApiExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ApiExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var requestId = GetRequestId(context);
            var postgresException = FindPostgresException(exception);
            context.Response.Clear();
            context.Response.ContentType = "application/problem+json";

            if (postgresException?.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                _logger.LogError(
                    exception,
                    "Database relation {RelationName} is missing while serving {RequestPath}. RequestId={RequestId}",
                    postgresException.TableName,
                    context.Request.Path,
                    requestId);

                var isCatalogueRequest = context.Request.Path.StartsWithSegments(
                    "/api/v1/academic/subjects",
                    StringComparison.OrdinalIgnoreCase);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsJsonAsync(new ApiFailure(
                    isCatalogueRequest ? "CURRICULUM_CATALOGUE_SCHEMA_UNAVAILABLE" : "DATABASE_SCHEMA_UNAVAILABLE",
                    isCatalogueRequest
                        ? "The official subject catalogue is temporarily unavailable because its database schema is not ready. No subjects were enrolled."
                        : "This service is temporarily unavailable because its database schema is not ready.",
                    requestId));
                return;
            }

            _logger.LogError(exception, "Unhandled API exception. RequestId={RequestId}", requestId);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ApiFailure(
                "INTERNAL_SERVER_ERROR",
                "An unexpected server error occurred. Retry later or contact support with the request ID.",
                requestId));
        }
    }

    private static string GetRequestId(HttpContext context)
    {
        var railwayRequestId = context.Request.Headers["x-railway-request-id"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(railwayRequestId) &&
            railwayRequestId.Length <= 128 &&
            railwayRequestId.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_'))
        {
            return railwayRequestId;
        }

        return context.TraceIdentifier;
    }

    private static PostgresException? FindPostgresException(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgresException)
            {
                return postgresException;
            }
        }

        return null;
    }

    private sealed record ApiFailure(string Code, string Message, string RequestId);
}
