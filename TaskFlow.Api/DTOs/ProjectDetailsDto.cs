using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs
{
    public class ProjectDetailsDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<TaskWithCommentsDto> Tasks { get; set; } = new();

    }
    public class TaskWithCommentsDto
    {
        public int TaskItemId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public TaskItemStatus Status { get; set; } 
        public List<CommentDto> Comments { get; set; } = new();
    }
}
