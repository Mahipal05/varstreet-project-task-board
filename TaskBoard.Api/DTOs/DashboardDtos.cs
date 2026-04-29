using TaskBoard.Api.Models;

namespace TaskBoard.Api.DTOs;

public sealed class DashboardSummaryDto
{
    public int TotalProjects { get; init; }

    public int TotalTasks { get; init; }

    public StatusSummaryDto TasksByStatus { get; init; } = new();

    public int OverdueCount { get; init; }

    public int DueWithin7DaysCount { get; init; }

    public IReadOnlyCollection<UpcomingTaskDto> UpcomingTasks { get; init; } = [];
}

public sealed class UpcomingTaskDto
{
    public int Id { get; init; }

    public int ProjectId { get; init; }

    public string ProjectName { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public DateTime DueDate { get; init; }

    public TaskPriority Priority { get; init; }

    public TaskProgressStatus Status { get; init; }
}
