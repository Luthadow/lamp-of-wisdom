using System.Text.Json;
using LampOfWisdom.Backend.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace LampOfWisdom.Backend.Tests;

public static class ApiExceptionHandlingTests
{
    public static async Task RunAllTestsAsync()
    {
        await MissingCatalogueTableProducesActionableServiceUnavailable();
        await OtherMissingTableProducesServiceUnavailable();
        await UnexpectedFailureDoesNotExposeExceptionDetails();
        Console.WriteLine("API exception handling checks passed (3).");
    }

    private static async Task MissingCatalogueTableProducesActionableServiceUnavailable()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/academic/subjects";
        context.Request.Headers["x-railway-request-id"] = "lKcRzQjbS_q0gZCi8u2xcg";
        var middleware = new ApiExceptionHandlingMiddleware(
            _ => throw new PostgresException(
                "relation does not exist",
                "ERROR",
                "ERROR",
                PostgresErrorCodes.UndefinedTable),
            NullLogger<ApiExceptionHandlingMiddleware>.Instance);

        await InvokeAndReadAsync(middleware, context);
        using var body = await ReadJsonAsync(context);

        Assert(context.Response.StatusCode == StatusCodes.Status503ServiceUnavailable,
            "A missing curriculum table should return HTTP 503, not an opaque HTTP 500.");
        Assert(body.RootElement.GetProperty("code").GetString() == "CURRICULUM_CATALOGUE_SCHEMA_UNAVAILABLE",
            "The catalogue failure should have a stable error code.");
        Assert(body.RootElement.GetProperty("message").GetString()!.Contains("No subjects were enrolled.", StringComparison.Ordinal),
            "The message should explain that the registration attempt did not enrol any subjects.");
        Assert(body.RootElement.GetProperty("requestId").GetString() == "lKcRzQjbS_q0gZCi8u2xcg",
            "The Railway correlation ID, including underscores, should be preserved.");
    }

    private static async Task OtherMissingTableProducesServiceUnavailable()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/school/staff";
        var middleware = new ApiExceptionHandlingMiddleware(
            _ => throw new PostgresException(
                "relation does not exist",
                "ERROR",
                "ERROR",
                PostgresErrorCodes.UndefinedTable),
            NullLogger<ApiExceptionHandlingMiddleware>.Instance);

        await InvokeAndReadAsync(middleware, context);
        using var body = await ReadJsonAsync(context);

        Assert(context.Response.StatusCode == StatusCodes.Status503ServiceUnavailable,
            "A missing application table should return HTTP 503.");
        Assert(body.RootElement.GetProperty("code").GetString() == "DATABASE_SCHEMA_UNAVAILABLE",
            "Non-catalogue schema failures should not be reported as catalogue failures.");
    }

    private static async Task UnexpectedFailureDoesNotExposeExceptionDetails()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/academic/subjects";
        var middleware = new ApiExceptionHandlingMiddleware(
            _ => throw new InvalidOperationException("sensitive internal detail"),
            NullLogger<ApiExceptionHandlingMiddleware>.Instance);

        await InvokeAndReadAsync(middleware, context);
        using var body = await ReadJsonAsync(context);

        Assert(context.Response.StatusCode == StatusCodes.Status500InternalServerError,
            "Unexpected exceptions should return HTTP 500.");
        Assert(!body.RootElement.GetProperty("message").GetString()!.Contains("sensitive internal detail", StringComparison.Ordinal),
            "Internal exception details must not be sent to API clients.");
    }

    private static async Task InvokeAndReadAsync(ApiExceptionHandlingMiddleware middleware, HttpContext context)
    {
        context.Response.Body = new MemoryStream();
        await middleware.InvokeAsync(context);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonDocument.ParseAsync(context.Response.Body);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"API exception handling test failed: {message}");
        }
    }
}
