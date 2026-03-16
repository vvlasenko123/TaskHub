using System.Diagnostics;

namespace Api.Middleware;

/// <summary>
/// Middleware для измерения времени обработки HTTP запросов.
/// Добавляет заголовок X-Response-Time-Ms с временем выполнения запроса в миллисекундах.
/// </summary>
public class ResponseTimeMiddleware
{
    private readonly RequestDelegate _next;

    public ResponseTimeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// Обрабатывает HTTP запрос, измеряя время его выполнения.
    /// </summary>
    /// <param name="context">Контекст HTTP запроса</param>
    public async Task InvokeAsync(HttpContext context)
    {
        // Запускаем измерение времени
        var stopwatch = Stopwatch.StartNew();

        // Регистрируем callback, который добавит заголовок с временем ответа
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            context.Response.Headers["X-Response-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        // Передаем управление следующему middleware в конвейере
        await _next(context);
    }
}