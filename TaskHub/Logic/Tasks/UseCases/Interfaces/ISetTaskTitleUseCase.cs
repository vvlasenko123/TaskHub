namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase изменения названия задачи
/// </summary>
public interface ISetTaskTitleUseCase
{
    /// <summary>
    /// Выполнить изменение названия задачи
    /// </summary>
    /// <param name="taskId">Идентификатор задачи</param>
    /// <param name="title">Новое название задачи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task ExecuteAsync(Guid taskId, string? title, CancellationToken cancellationToken);
}
