using System.Diagnostics;
using System.Globalization;

namespace Api.Middlewares;

/// <summary>
/// Middleware that measures the execution time of the HTTP request pipeline
/// Appends the <see cref="ElapsedHeader"/> header to the HTTP response,
/// where the value is the total elapsed time in ms with two decimal places of precision (e.g., "420.67")
/// </summary>
public sealed class ResponseTimeMiddleware
{
    private const string ElapsedHeader = "X-Response-Time-Ms";

    private readonly RequestDelegate _next;

    public ResponseTimeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var timestamp = Stopwatch.GetTimestamp();

        context.Response.OnStarting(() =>
        {
            var elapsed = Stopwatch.GetElapsedTime(timestamp);
            context.Response.Headers[ElapsedHeader] = elapsed.TotalMilliseconds.ToString("F2", CultureInfo.InvariantCulture);
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
