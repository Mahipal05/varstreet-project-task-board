using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Services.Implementations;

public sealed class CommentService(AppDbContext dbContext) : ICommentService
{
    public async Task<IReadOnlyCollection<CommentDto>> GetCommentsForTaskAsync(int taskId)
    {
        var taskExists = await dbContext.Tasks.AnyAsync(task => task.Id == taskId);

        if (!taskExists)
        {
            throw new NotFoundException($"Task {taskId} was not found.");
        }

        return await dbContext.Comments
            .AsNoTracking()
            .Where(comment => comment.TaskId == taskId)
            .OrderByDescending(comment => comment.CreatedAt)
            .Select(comment => new CommentDto
            {
                Id = comment.Id,
                TaskId = comment.TaskId,
                Author = comment.Author,
                Body = comment.Body,
                CreatedAt = comment.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CommentDto> CreateCommentAsync(int taskId, CommentCreateRequest request)
    {
        var taskExists = await dbContext.Tasks.AnyAsync(task => task.Id == taskId);

        if (!taskExists)
        {
            throw new NotFoundException($"Task {taskId} was not found.");
        }

        var comment = new Comment
        {
            TaskId = taskId,
            Author = request.Author.Trim(),
            Body = request.Body.Trim()
        };

        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync();

        return new CommentDto
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            Author = comment.Author,
            Body = comment.Body,
            CreatedAt = comment.CreatedAt
        };
    }

    public async Task DeleteCommentAsync(int id)
    {
        var comment = await dbContext.Comments.FirstOrDefaultAsync(item => item.Id == id);

        if (comment is null)
        {
            throw new NotFoundException($"Comment {id} was not found.");
        }

        dbContext.Comments.Remove(comment);
        await dbContext.SaveChangesAsync();
    }
}
