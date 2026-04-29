using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Services.Implementations;

public sealed class TaskService(AppDbContext dbContext) : ITaskService
{
    public async Task<PagedResponse<TaskListItemDto>> GetProjectTasksAsync(int projectId, TaskQueryParameters queryParameters)
    {
        var projectExists = await dbContext.Projects.AnyAsync(project => project.Id == projectId);

        if (!projectExists)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }

        IQueryable<TaskItem> query = dbContext.Tasks
            .AsNoTracking()
            .Include(task => task.Comments)
            .Where(task => task.ProjectId == projectId);

        if (queryParameters.Status.HasValue)
        {
            query = query.Where(task => task.Status == queryParameters.Status.Value);
        }

        if (queryParameters.Priority.HasValue)
        {
            query = query.Where(task => task.Priority == queryParameters.Priority.Value);
        }

        query = (queryParameters.SortBy, queryParameters.SortDir) switch
        {
            ("dueDate", "asc") => query.OrderBy(task => task.DueDate == null).ThenBy(task => task.DueDate),
            ("dueDate", _) => query.OrderBy(task => task.DueDate == null).ThenByDescending(task => task.DueDate),
            ("priority", "asc") => query.OrderBy(task => task.Priority).ThenByDescending(task => task.CreatedAt),
            ("priority", _) => query.OrderByDescending(task => task.Priority).ThenByDescending(task => task.CreatedAt),
            ("createdAt", "asc") => query.OrderBy(task => task.CreatedAt),
            _ => query.OrderByDescending(task => task.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)queryParameters.PageSize);

        var tasks = await query
            .Skip((queryParameters.Page - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        return new PagedResponse<TaskListItemDto>
        {
            Data = tasks.Select(ProjectService.MapTaskListItem).ToList(),
            Page = queryParameters.Page,
            PageSize = queryParameters.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<TaskDetailDto> GetTaskByIdAsync(int id)
    {
        var task = await dbContext.Tasks
            .AsNoTracking()
            .Include(item => item.Project)
            .Include(item => item.Comments.OrderByDescending(comment => comment.CreatedAt))
            .FirstOrDefaultAsync(task => task.Id == id);

        if (task is null)
        {
            throw new NotFoundException($"Task {id} was not found.");
        }

        return MapTaskDetail(task);
    }

    public async Task<TaskDetailDto> CreateTaskAsync(int projectId, TaskCreateRequest request)
    {
        var project = await dbContext.Projects.FirstOrDefaultAsync(project => project.Id == projectId);

        if (project is null)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }

        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Priority = request.Priority!.Value,
            Status = request.Status!.Value,
            DueDate = request.DueDate
        };

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        return await GetTaskByIdAsync(task.Id);
    }

    public async Task<TaskDetailDto> UpdateTaskAsync(int id, TaskUpdateRequest request)
    {
        var task = await dbContext.Tasks
            .Include(item => item.Project)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (task is null)
        {
            throw new NotFoundException($"Task {id} was not found.");
        }

        task.Title = request.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        task.Priority = request.Priority!.Value;
        task.Status = request.Status!.Value;
        task.DueDate = request.DueDate;

        await dbContext.SaveChangesAsync();

        return await GetTaskByIdAsync(task.Id);
    }

    public async Task DeleteTaskAsync(int id)
    {
        var task = await dbContext.Tasks.FirstOrDefaultAsync(item => item.Id == id);

        if (task is null)
        {
            throw new NotFoundException($"Task {id} was not found.");
        }

        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync();
    }

    private static TaskDetailDto MapTaskDetail(TaskItem task)
    {
        return new TaskDetailDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name ?? string.Empty,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            Comments = task.Comments
                .OrderByDescending(comment => comment.CreatedAt)
                .Select(comment => new CommentDto
                {
                    Id = comment.Id,
                    TaskId = comment.TaskId,
                    Author = comment.Author,
                    Body = comment.Body,
                    CreatedAt = comment.CreatedAt
                })
                .ToList()
        };
    }
}
