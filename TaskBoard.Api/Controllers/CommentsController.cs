using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CommentsController(ICommentService commentService) : ControllerBase
{
    [HttpGet("tasks/{taskId:int}/comments")]
    public async Task<ActionResult<IReadOnlyCollection<CommentDto>>> GetComments(int taskId)
    {
        var comments = await commentService.GetCommentsForTaskAsync(taskId);
        return Ok(comments);
    }

    [HttpPost("tasks/{taskId:int}/comments")]
    public async Task<ActionResult<CommentDto>> CreateComment(int taskId, CommentCreateRequest request)
    {
        var comment = await commentService.CreateCommentAsync(taskId, request);
        return CreatedAtAction(nameof(GetComments), new { taskId }, comment);
    }

    [HttpDelete("comments/{id:int}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        await commentService.DeleteCommentAsync(id);
        return NoContent();
    }
}
