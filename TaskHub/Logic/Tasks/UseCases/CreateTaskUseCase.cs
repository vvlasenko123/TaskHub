using Dal.Repositories.Interfaces;
using Logic.Tasks.Models;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.UseCases;

/// <inheritdoc />
internal sealed class CreateTaskUseCase : ICreateTaskUseCase
{
    /// <summary>
    /// Репозиторий задач
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public CreateTaskUseCase(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task<TaskModel> ExecuteAsync(string? title, Guid createdByUserId, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.CreateTaskAsync(title, createdByUserId, DateTimeOffset.UtcNow, cancellationToken);
        return new TaskModel(task.Id, task.Title, task.CreatedByUserId, task.CreatedUtc);
    }
}
