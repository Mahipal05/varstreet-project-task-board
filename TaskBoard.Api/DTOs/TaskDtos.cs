using System.ComponentModel.DataAnnotations;
using TaskBoard.Api.Common;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.DTOs;

public sealed class TaskCreateRequest
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }

    [Required]
    [EnumDataType(typeof(TaskProgressStatus))]
    public TaskProgressStatus? Status { get; set; }

    [TodayOrFutureDate(ErrorMessage = "Due date must be today or in the future when creating a task.")]
    public DateTime? DueDate { get; set; }
}

public sealed class TaskUpdateRequest
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }

    [Required]
    [EnumDataType(typeof(TaskProgressStatus))]
    public TaskProgressStatus? Status { get; set; }

    public DateTime? DueDate { get; set; }
}

public sealed class TaskQueryParameters
{
    [EnumDataType(typeof(TaskProgressStatus))]
    public TaskProgressStatus? Status { get; init; }

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; init; }

    [RegularExpression("^(dueDate|priority|createdAt)$", ErrorMessage = "sortBy must be one of dueDate, priority, or createdAt.")]
    public string SortBy { get; init; } = "createdAt";

    [RegularExpression("^(asc|desc)$", ErrorMessage = "sortDir must be asc or desc.")]
    public string SortDir { get; init; } = "desc";

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 50)]
    public int PageSize { get; init; } = 10;
}

public sealed class TaskListItemDto
{
    public int Id { get; init; }

    public int ProjectId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public TaskPriority Priority { get; init; }

    public TaskProgressStatus Status { get; init; }

    public DateTime? DueDate { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }

    public int CommentCount { get; init; }
}

public sealed class TaskDetailDto
{
    public int Id { get; init; }

    public int ProjectId { get; init; }

    public string ProjectName { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public TaskPriority Priority { get; init; }

    public TaskProgressStatus Status { get; init; }

    public DateTime? DueDate { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }

    public IReadOnlyCollection<CommentDto> Comments { get; init; } = [];
}

public sealed class PagedResponse<T>
{
    public IReadOnlyCollection<T> Data { get; init; } = [];

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }
}
