using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/")]
    public class CommentsController:ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("tasks/{taskId}/comments")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByTask(int taskId)
        {
            var comments=await _commentService.GetCommentsByTasksAsync(taskId);
           return comments == null ? NotFound() : Ok(comments);
        }
        [HttpPost("tasks/{taskId}/comments")]
        public async Task<ActionResult<CommentDto>> CreateComment(int taskId, CreateCommentDto dto)
        {
            var created =await _commentService.CreateCommentAsync(taskId, dto);
            return created == null ? NotFound() : CreatedAtAction(nameof(GetCommentsByTask), new{ taskId }, created);
        }
        [HttpPatch("comments/{id}/status")]
        public async Task<IActionResult> ResolveComment(int id,UpdateCommentStatusDto dto)
        {
            var status =await _commentService.ResolveCommentAsync(id, dto);
            return status ? NoContent() : NotFound();
        }
    }
}
