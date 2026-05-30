namespace Api.Controllers.Tasks.Request;

/// <summary>
/// Запрос на изменение названия задачи
/// </summary>
public record SetTaskTitleRequest
{
    /// <summary>
    /// Название задачи
    /// </summary>
    public string? Title { get; init; }
}
