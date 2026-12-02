using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class InMemoryCommentService //: ICommentService
    {
        private readonly List<Comment> _comments = new();
        private readonly ITaskService _taskService;
        private readonly ILogger<InMemoryCommentService> _logger;
        private int _nextId = 1;
        
        public InMemoryCommentService(ITaskService taskService,ILogger<InMemoryCommentService> logger) 
        {
            _taskService = taskService;
            _logger= logger;
        }
        private static CommentDto ToDto(Comment comment) => new CommentDto()
        {
            CommentId = comment.CommentId,
            CommentTitle = comment.CommentTitle,
            Status = comment.CommentStatus,
            TaskId=comment.TaskItemId,
            CreatedAt = comment.CreatedAt,
            ModifiedAt = comment.ModifiedAt
        };
        public CommentDto? CreateComment(int taskId,CreateCommentDto comment)
        {
            //if (_taskService.GetTaskById(taskId) == null)
            //{
            //    _logger.LogWarning("Cannot create comment:task {TaskId} not found", taskId);
            //    return null;
            //}
            var created = new Comment
            {
                CommentId = _nextId++,
                CommentTitle = comment.CommentTitle,
                CommentStatus = CommentStatus.Unresolved,
                TaskItemId = taskId
            };
            _comments.Add(created);
            _logger.LogInformation("Created comment {CommentId} for task {TaskId}", created.CommentId, taskId);
            return ToDto(created);
        }

        public IEnumerable<CommentDto>? GetCommentsByTasks(int taskId)
        {
            //if (_taskService.GetTaskById(taskId) == null) return null;
            return _comments.Where(c => c.TaskItemId == taskId).Select(ToDto).ToList();
        }

        public bool ResolveComment(int commentId,UpdateCommentStatusDto dto)
        {
            var selectedComment = _comments.FirstOrDefault(c => c.CommentId == commentId);
            if ( selectedComment!= null)
            {
                selectedComment.CommentStatus = dto.Status;
                selectedComment.ModifiedAt = DateTime.UtcNow;
                return true;
            }
             return false;
        }
    }
}
