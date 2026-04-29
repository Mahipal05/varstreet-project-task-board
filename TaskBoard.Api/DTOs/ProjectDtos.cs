using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.DTOs;

public sealed class ProjectCreateRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}

public sealed class ProjectUpdateRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}

public sealed class StatusSummaryDto
{
    public int Todo { get; init; }

    public int InProgress { get; init; }

    public int Review { get; init; }

    public int Done { get; init; }

    public int Total { get; init; }
}

public sealed class ProjectListItemDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime CreatedAt { get; init; }

    public StatusSummaryDto TaskCounts { get; init; } = new();
}

public sealed class ProjectDetailDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime CreatedAt { get; init; }

    public StatusSummaryDto TaskCounts { get; init; } = new();

    public IReadOnlyCollection<TaskListItemDto> Tasks { get; init; } = [];
}
