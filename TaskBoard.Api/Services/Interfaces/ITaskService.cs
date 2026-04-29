using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services.Interfaces;

public interface ITaskService
{
    Task<PagedResponse<TaskListItemDto>> GetProjectTasksAsync(int projectId, TaskQueryParameters queryParameters);

    Task<TaskDetailDto> GetTaskByIdAsync(int id);

    Task<TaskDetailDto> CreateTaskAsync(int projectId, TaskCreateRequest request);

    Task<TaskDetailDto> UpdateTaskAsync(int id, TaskUpdateRequest request);

    Task DeleteTaskAsync(int id);
}
