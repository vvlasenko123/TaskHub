using Logic.Tasks.Models;

namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase создания задачи
/// </summary>
public interface ICreateTaskUseCase
{
    /// <summary>
    /// Выполнить создание задачи
    /// </summary>
    /// <param name="title">Название задачи</param>
    /// <param name="createdByUserId">Идентификатор пользователя, создавшего задачу</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Созданная задача</returns>
    Task<TaskModel> ExecuteAsync(string? title, Guid createdByUserId, CancellationToken cancellationToken);
}
