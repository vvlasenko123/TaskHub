namespace Logic.Tasks.UseCases.Interfaces;

/// <summary>
/// UseCase удаления всех задач
/// </summary>
public interface IDeleteTasksUseCase
{
    /// <summary>
    /// Выполнить удаление всех задач
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    Task ExecuteAsync(CancellationToken cancellationToken);
}
