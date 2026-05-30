using Logic.Tasks.Models;

namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase получения задачи по идентификатору
/// </summary>
public interface IGetTaskUseCase
{
    /// <summary>
    /// Выполнить получение задачи по идентификатору
    /// </summary>
    /// <param name="taskId">Идентификатор задачи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача или null, если задача не найдена</returns>
    Task<TaskModel?> ExecuteAsync(Guid taskId, CancellationToken cancellationToken);
}
