using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CommentService> _logger;

        public CommentService(AppDbContext db, ILogger<CommentService> logger)
        {
            _db = db;
            _logger = logger;
        }
        private static CommentDto ToDto(Comment c) => new CommentDto()
        {
            CommentId=c.CommentId,
            CommentTitle = c.CommentTitle,
            TaskId = c.TaskItemId,
            Status = c.CommentStatus,
            CreatedAt = c.CreatedAt,
            ModifiedAt = c.ModifiedAt
        };
        public async Task<CommentDto?> CreateCommentAsync(int taskId, CreateCommentDto comment)
        {
            var selectedTask = await _db.TaskItems.AnyAsync(t => t.TaskItemId == taskId);
            if (!selectedTask)
            {
                _logger.LogWarning("cannot add comment as task {TaskId} not found", taskId);
                return null;
            }
            var created = new Comment()
            {
                CommentTitle = comment.CommentTitle,
                TaskItemId = taskId,
                CommentStatus = CommentStatus.Unresolved,
            };
            _db.Comments.Add(created);
            await _db.SaveChangesAsync();
            _logger.LogInformation("comment added successfully");
            return ToDto(created);
        }

        public async Task<IEnumerable<CommentDto>?> GetCommentsByTasksAsync(int taskId)
        {
            var selectedTask=await _db.TaskItems.AnyAsync(_ => _.TaskItemId == taskId);
            if(!selectedTask)
            {
                _logger.LogWarning("task {TaskId} not found", taskId);
                return null;
            }
            var comments=await _db.Comments.AsNoTracking().Where(c=>c.TaskItemId== taskId).ToListAsync();
            return comments.Select(ToDto).ToList();
        }

        public async Task<bool> ResolveCommentAsync(int commentId, UpdateCommentStatusDto dto)
        {
            var selectedComment = await _db.Comments.FirstOrDefaultAsync(_ => _.CommentId == commentId);
            if (selectedComment==null)
            {
                _logger.LogWarning("comment {CommentId} not found", commentId);
                return false;
            }
            selectedComment.CommentStatus = dto.Status;
            selectedComment.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            _logger.LogInformation("comment {CommentId} status updated", commentId);
            return true;
        }
    }
}
