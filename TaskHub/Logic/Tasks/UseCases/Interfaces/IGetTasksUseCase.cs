using Logic.Tasks.Models;

namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase получения всех задач
/// </summary>
public interface IGetTasksUseCase
{
    /// <summary>
    /// Выполнить получение всех задач
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список задач</returns>
    Task<IReadOnlyCollection<TaskModel>> ExecuteAsync(CancellationToken cancellationToken);
}
