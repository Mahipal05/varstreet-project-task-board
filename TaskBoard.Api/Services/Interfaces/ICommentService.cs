using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services.Interfaces;

public interface ICommentService
{
    Task<IReadOnlyCollection<CommentDto>> GetCommentsForTaskAsync(int taskId);

    Task<CommentDto> CreateCommentAsync(int taskId, CommentCreateRequest request);

    Task DeleteCommentAsync(int id);
}
