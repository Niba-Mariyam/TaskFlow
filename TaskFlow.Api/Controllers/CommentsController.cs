using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/")]
    public class CommentsController:ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("tasks/{taskId}/comments")]
        public ActionResult<IEnumerable<CommentDto>> GetCommentsByTask(int taskId)
        {
            var comments=_commentService.GetCommentsByTasks(taskId);
           return comments == null ? NotFound() : Ok(comments);
        }
        [HttpPost("tasks/{taskId}/comments")]
        public ActionResult<CommentDto> CreateComment(int taskId, CreateCommentDto dto)
        {
            var created = _commentService.CreateComment(taskId, dto);
            return created == null ? NotFound() : CreatedAtAction(nameof(GetCommentsByTask), new{ taskId }, created);
        }
        [HttpPatch("comments/{id}/status")]
        public IActionResult ResolveComment(int id,UpdateCommentStatusDto dto)
        {
            var status = _commentService.ResolveComment(id, dto);
            return status ? NoContent() : NotFound();
        }
    }
}
