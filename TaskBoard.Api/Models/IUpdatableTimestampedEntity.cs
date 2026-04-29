namespace TaskBoard.Api.Models;

public interface IUpdatableTimestampedEntity : ITimestampedEntity
{
    DateTime UpdatedAt { get; set; }
}
