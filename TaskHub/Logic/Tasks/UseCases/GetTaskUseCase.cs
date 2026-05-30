using Dal.Repositories.Interfaces;
using Logic.Tasks.Models;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.UseCases;

/// <inheritdoc />
internal sealed class GetTaskUseCase : IGetTaskUseCase
{
    /// <summary>
    /// Репозиторий задач
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public GetTaskUseCase(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task<TaskModel?> ExecuteAsync(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetTaskByIdAsync(taskId, cancellationToken);

        if (task is null)
        {
            return null;
        }

        return new TaskModel(task.Id, task.Title, task.CreatedByUserId, task.CreatedUtc);
    }
}
