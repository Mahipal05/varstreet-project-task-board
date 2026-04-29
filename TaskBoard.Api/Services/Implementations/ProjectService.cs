using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Services.Implementations;

public sealed class ProjectService(AppDbContext dbContext) : IProjectService
{
    public async Task<IReadOnlyCollection<ProjectListItemDto>> GetProjectsAsync()
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.Tasks)
            .OrderBy(project => project.Name)
            .ToListAsync();

        return projects
            .Select(project => new ProjectListItemDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                TaskCounts = BuildStatusSummary(project.Tasks)
            })
            .ToList();
    }

    public async Task<ProjectDetailDto> GetProjectByIdAsync(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.Tasks)
                .ThenInclude(task => task.Comments)
            .FirstOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            throw new NotFoundException($"Project {id} was not found.");
        }

        var orderedTasks = project.Tasks
            .OrderBy(task => task.Status)
            .ThenBy(task => task.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(task => task.CreatedAt)
            .ToList();

        return new ProjectDetailDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            TaskCounts = BuildStatusSummary(project.Tasks),
            Tasks = orderedTasks.Select(MapTaskListItem).ToList()
        };
    }

    public async Task<ProjectDetailDto> CreateProjectAsync(ProjectCreateRequest request)
    {
        await EnsureUniqueProjectNameAsync(request.Name);

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync();

        return await GetProjectByIdAsync(project.Id);
    }

    public async Task<ProjectDetailDto> UpdateProjectAsync(int id, ProjectUpdateRequest request)
    {
        var project = await dbContext.Projects.FirstOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            throw new NotFoundException($"Project {id} was not found.");
        }

        await EnsureUniqueProjectNameAsync(request.Name, id);

        project.Name = request.Name.Trim();
        project.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        await dbContext.SaveChangesAsync();

        return await GetProjectByIdAsync(project.Id);
    }

    public async Task DeleteProjectAsync(int id)
    {
        var project = await dbContext.Projects.FirstOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            throw new NotFoundException($"Project {id} was not found.");
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync();
    }

    private async Task EnsureUniqueProjectNameAsync(string name, int? existingProjectId = null)
    {
        var normalizedName = name.Trim().ToLower();
        var nameExists = await dbContext.Projects
            .AnyAsync(project => project.Name.ToLower() == normalizedName &&
                (!existingProjectId.HasValue || project.Id != existingProjectId.Value));

        if (nameExists)
        {
            throw new ConflictException("A project with that name already exists.");
        }
    }

    internal static StatusSummaryDto BuildStatusSummary(IEnumerable<TaskItem> tasks)
    {
        var taskList = tasks.ToList();

        return new StatusSummaryDto
        {
            Todo = taskList.Count(task => task.Status == TaskProgressStatus.Todo),
            InProgress = taskList.Count(task => task.Status == TaskProgressStatus.InProgress),
            Review = taskList.Count(task => task.Status == TaskProgressStatus.Review),
            Done = taskList.Count(task => task.Status == TaskProgressStatus.Done),
            Total = taskList.Count
        };
    }

    internal static TaskListItemDto MapTaskListItem(TaskItem task)
    {
        return new TaskListItemDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            CommentCount = task.Comments.Count
        };
    }
}
