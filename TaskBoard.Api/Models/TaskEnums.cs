namespace TaskBoard.Api.Models;

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum TaskProgressStatus
{
    Todo = 0,
    InProgress = 1,
    Review = 2,
    Done = 3
}
