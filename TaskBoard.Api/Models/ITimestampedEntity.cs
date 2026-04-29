namespace TaskBoard.Api.Models;

public interface ITimestampedEntity
{
    DateTime CreatedAt { get; set; }
}
