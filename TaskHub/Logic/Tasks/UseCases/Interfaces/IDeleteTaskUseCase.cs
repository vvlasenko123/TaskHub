namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase удаления задачи по идентификатору
/// </summary>
public interface IDeleteTaskUseCase
{
    /// <summary>
    /// Выполнить удаление задачи по идентификатору
    /// </summary>
    /// <param name="taskId">Идентификатор задачи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>true, если задача удалена, иначе false</returns>
    Task<bool> ExecuteAsync(Guid taskId, CancellationToken cancellationToken);
}
