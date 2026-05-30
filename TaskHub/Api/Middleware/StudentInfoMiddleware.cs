namespace Api.Middleware;

/// <summary>
/// Middleware для добавления информации о студенте в заголовки ответа
/// </summary>
public class StudentInfoMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// Конструктор middleware
    /// </summary>
    /// <param name="next">Следующий middleware в конвейере</param>
    public StudentInfoMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// Обработка HTTP-запроса
    /// </summary>
    /// <param name="context">HTTP контекст</param>
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Student-Group"] = "RI-240947";
            context.Response.Headers["X-Student-Name"] = "Khaliullin Almaz Ildarovich";
            return Task.CompletedTask;
        });
        await _next(context);
    }
}