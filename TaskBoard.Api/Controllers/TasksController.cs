using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet("projects/{projectId:int}/tasks")]
    public async Task<ActionResult<PagedResponse<TaskListItemDto>>> GetProjectTasks(int projectId, [FromQuery] TaskQueryParameters queryParameters)
    {
        var tasks = await taskService.GetProjectTasksAsync(projectId, queryParameters);
        return Ok(tasks);
    }

    [HttpPost("projects/{projectId:int}/tasks")]
    public async Task<ActionResult<TaskDetailDto>> CreateTask(int projectId, TaskCreateRequest request)
    {
        var task = await taskService.CreateTaskAsync(projectId, request);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpGet("tasks/{id:int}")]
    public async Task<ActionResult<TaskDetailDto>> GetTask(int id)
    {
        var task = await taskService.GetTaskByIdAsync(id);
        return Ok(task);
    }

    [HttpPut("tasks/{id:int}")]
    public async Task<ActionResult<TaskDetailDto>> UpdateTask(int id, TaskUpdateRequest request)
    {
        var task = await taskService.UpdateTaskAsync(id, request);
        return Ok(task);
    }

    [HttpDelete("tasks/{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        await taskService.DeleteTaskAsync(id);
        return NoContent();
    }
}
