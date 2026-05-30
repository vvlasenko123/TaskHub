using Dal.Repositories.Interfaces;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.UseCases;

/// <inheritdoc />
internal sealed class DeleteTasksUseCase : IDeleteTasksUseCase
{
    /// <summary>
    /// Репозиторий задач
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public DeleteTasksUseCase(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await _taskRepository.DeleteAllTasksAsync(cancellationToken);
    }
}
