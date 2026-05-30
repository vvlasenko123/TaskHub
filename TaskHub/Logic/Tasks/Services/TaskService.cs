using Logic.Tasks.Models;
using Logic.Tasks.Services.Interfaces;
using Logic.Tasks.UseCases.Interfaces;

namespace Logic.Tasks.Services;

/// <inheritdoc />
internal sealed class TaskService : ITaskService
{
    /// <summary>
    /// UseCase создания задачи
    /// </summary>
    private readonly ICreateTaskUseCase _createTaskUseCase;

    /// <summary>
    /// UseCase получения всех задач
    /// </summary>
    private readonly IGetTasksUseCase _getTasksUseCase;

    /// <summary>
    /// UseCase получения задачи по идентификатору
    /// </summary>
    private readonly IGetTaskUseCase _getTaskUseCase;

    /// <summary>
    /// UseCase изменения названия задачи
    /// </summary>
    private readonly ISetTaskTitleUseCase _setTaskTitleUseCase;

    /// <summary>
    /// UseCase удаления задачи
    /// </summary>
    private readonly IDeleteTaskUseCase _deleteTaskUseCase;

    /// <summary>
    /// UseCase удаления всех задач
    /// </summary>
    private readonly IDeleteTasksUseCase _deleteTasksUseCase;

    public TaskService(
        ICreateTaskUseCase createTaskUseCase,
        IGetTasksUseCase getTasksUseCase,
        IGetTaskUseCase getTaskUseCase,
        ISetTaskTitleUseCase setTaskTitleUseCase,
        IDeleteTaskUseCase deleteTaskUseCase,
        IDeleteTasksUseCase deleteTasksUseCase)
    {
        _createTaskUseCase = createTaskUseCase;
        _getTasksUseCase = getTasksUseCase;
        _getTaskUseCase = getTaskUseCase;
        _setTaskTitleUseCase = setTaskTitleUseCase;
        _deleteTaskUseCase = deleteTaskUseCase;
        _deleteTasksUseCase = deleteTasksUseCase;
    }

    /// <inheritdoc />
    public Task<TaskModel> CreateTaskAsync(string? title, Guid createdByUserId, CancellationToken cancellationToken)
    {
        return _createTaskUseCase.ExecuteAsync(title, createdByUserId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyCollection<TaskModel>> GetAllTasksAsync(CancellationToken cancellationToken)
    {
        return _getTasksUseCase.ExecuteAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<TaskModel?> GetTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return _getTaskUseCase.ExecuteAsync(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public Task SetTaskTitleAsync(Guid taskId, string? title, CancellationToken cancellationToken)
    {
        return _setTaskTitleUseCase.ExecuteAsync(taskId, title, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return _deleteTaskUseCase.ExecuteAsync(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteAllTasksAsync(CancellationToken cancellationToken)
    {
        return _deleteTasksUseCase.ExecuteAsync(cancellationToken);
    }
}
