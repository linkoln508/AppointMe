using System.Diagnostics;
using AppointMe.Api.Options;
using Microsoft.Extensions.Options;

namespace AppointMe.Api.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;
    private readonly int _slowThresholdMs;
    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger, IOptions<RequestTimingOptions> options)
    {
        _next = next;
        _logger = logger;
        _slowThresholdMs = options.Value.SlowThresholdMs;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Elapsed-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });
        await _next(context);
        stopwatch.Stop();
        var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

        if (elapsedMilliseconds > _slowThresholdMs)
        {
            _logger.LogWarning("Slow request: {Method} {Path} took {ElapsedMilliseconds} ms", context.Request.Method, context.Request.Path, elapsedMilliseconds);
        }
    }
}
