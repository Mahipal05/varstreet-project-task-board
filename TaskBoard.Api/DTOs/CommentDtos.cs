using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.DTOs;

public sealed class CommentCreateRequest
{
    [Required]
    [StringLength(50)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Body { get; set; } = string.Empty;
}

public sealed class CommentDto
{
    public int Id { get; init; }

    public int TaskId { get; init; }

    public string Author { get; init; } = string.Empty;

    public string Body { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }
}
