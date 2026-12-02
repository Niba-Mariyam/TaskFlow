using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentDto>?> GetCommentsByTasksAsync(int taskId);
        Task<CommentDto?> CreateCommentAsync(int taskId,CreateCommentDto comment);
        Task<bool> ResolveCommentAsync(int commentId,UpdateCommentStatusDto dto);

    }
}
