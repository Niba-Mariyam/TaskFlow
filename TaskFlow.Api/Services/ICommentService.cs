using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public interface ICommentService
    {
        IEnumerable<CommentDto>? GetCommentsByTasks(int taskId);
        CommentDto? CreateComment(int taskId,CreateCommentDto comment);
        bool ResolveComment(int commentId,UpdateCommentStatusDto dto);

    }
}
