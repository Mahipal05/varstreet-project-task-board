using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.Models;

public sealed class Comment : ITimestampedEntity
{
    public int Id { get; set; }

    public int TaskId { get; set; }

    public TaskItem? Task { get; set; }

    [MaxLength(50)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
