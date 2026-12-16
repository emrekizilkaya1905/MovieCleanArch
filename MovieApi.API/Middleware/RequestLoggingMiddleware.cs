using System.Diagnostics;

namespace MovieApi.API.Middleware;

public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        var started = Stopwatch.GetTimestamp();
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var method = context.Request.Method;
        var path = context.Request.Path;

        logger.LogInformation("Started {Method} {Path} | TraceId: {TraceId}", method, path, traceId);
        await next(context);

        var status = context.Response.StatusCode;
        var level = status switch
        {
            >= 500 => LogLevel.Error,
            >= 400 => LogLevel.Warning,
            _ => LogLevel.Information
        };

        logger.Log(level, "Completed {Method} {Path} | HTTP {StatusCode} | {ElapsedMs:F1} ms | TraceId: {TraceId}",
            method, path, status, Stopwatch.GetElapsedTime(started).TotalMilliseconds, traceId);
    }
}
