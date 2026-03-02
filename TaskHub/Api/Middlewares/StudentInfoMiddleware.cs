namespace Api.Middlewares;

/// <summary>
/// Middleware that appends student info to the HTTP response
/// Adds the <see cref="NameHeader"/> and <see cref="GroupHeader"/> headers,
/// both filled with my (the commiter) actual data
/// </summary>
public sealed class StudentInfoMiddleware
{
    private const string NameHeader = "X-Student-Name";
    private const string GroupHeader = "X-Student-Group";

    private readonly RequestDelegate _next;

    public StudentInfoMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[NameHeader] = "Korotkov Egor Ivanovich";
            context.Response.Headers[GroupHeader] = "RI-240933";
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
