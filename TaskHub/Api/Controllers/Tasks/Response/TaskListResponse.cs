namespace Api.Controllers.Tasks.Response;

/// <summary>
/// Ответ со списком задач
/// </summary>
public record TaskListResponse
{
    /// <summary>
    /// Список задач
    /// </summary>
    public IReadOnlyCollection<TaskResponse> TaskList { get; init; }

    /// <summary>
    /// Создает ответ со списком задач
    /// </summary>
    /// <param name="taskList">Список задач</param>
    public TaskListResponse(IReadOnlyCollection<TaskResponse> taskList)
    {
        TaskList = taskList;
    }
}
