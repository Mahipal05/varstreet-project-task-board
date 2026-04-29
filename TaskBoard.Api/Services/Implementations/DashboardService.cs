using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Services.Implementations;

public sealed class DashboardService(AppDbContext dbContext) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var utcToday = DateTime.UtcNow.Date;
        var nextWeek = utcToday.AddDays(7);

        var tasks = await dbContext.Tasks
            .AsNoTracking()
            .Include(task => task.Project)
            .ToListAsync();

        var upcomingTasks = tasks
            .Where(task => task.DueDate.HasValue &&
                task.DueDate.Value.Date >= utcToday &&
                task.DueDate.Value.Date <= nextWeek &&
                task.Status != TaskProgressStatus.Done)
            .OrderBy(task => task.DueDate)
            .ThenByDescending(task => task.Priority)
            .Take(6)
            .Select(task => new UpcomingTaskDto
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                ProjectName = task.Project?.Name ?? string.Empty,
                Title = task.Title,
                DueDate = task.DueDate!.Value,
                Priority = task.Priority,
                Status = task.Status
            })
            .ToList();

        return new DashboardSummaryDto
        {
            TotalProjects = await dbContext.Projects.AsNoTracking().CountAsync(),
            TotalTasks = tasks.Count,
            TasksByStatus = ProjectService.BuildStatusSummary(tasks),
            OverdueCount = tasks.Count(task =>
                task.DueDate.HasValue &&
                task.DueDate.Value.Date < utcToday &&
                task.Status != TaskProgressStatus.Done),
            DueWithin7DaysCount = tasks.Count(task =>
                task.DueDate.HasValue &&
                task.DueDate.Value.Date >= utcToday &&
                task.DueDate.Value.Date <= nextWeek &&
                task.Status != TaskProgressStatus.Done),
            UpcomingTasks = upcomingTasks
        };
    }
}
