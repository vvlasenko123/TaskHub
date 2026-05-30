using Dal.Repositories.Interfaces;
using Logic.Tasks.Models;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.UseCases;

/// <inheritdoc />
internal sealed class GetTasksUseCase : IGetTasksUseCase
{
    /// <summary>
    /// Репозиторий задач
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public GetTasksUseCase(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<TaskModel>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var tasks = await _taskRepository.GetAllTasksAsync(cancellationToken);

        return tasks
            .Select(x => new TaskModel(x.Id, x.Title, x.CreatedByUserId, x.CreatedUtc))
            .ToList()
            .AsReadOnly();
    }
}
