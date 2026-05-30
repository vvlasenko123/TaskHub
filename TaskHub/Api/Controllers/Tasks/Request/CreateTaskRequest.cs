namespace Api.Controllers.Tasks.Request;

/// <summary>
/// Запрос на создание задачи
/// </summary>
public record CreateTaskRequest
{
    /// <summary>
    /// Название задачи
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Идентификатор пользователя, создавшего задачу
    /// </summary>
    public required Guid CreatedByUserId { get; init; }
}
