using Dal.Repositories.Interfaces;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.UseCases;

/// <inheritdoc />
internal sealed class SetTaskTitleUseCase : ISetTaskTitleUseCase
{
    /// <summary>
    /// Репозиторий задач
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public SetTaskTitleUseCase(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task ExecuteAsync(Guid taskId, string? title, CancellationToken cancellationToken)
    {
        await _taskRepository.SetTaskTitleAsync(taskId, title, cancellationToken);
    }
}
