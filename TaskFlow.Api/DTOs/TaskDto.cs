using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs
{
    public class TaskDto
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProjectId { get; set; }
        public TaskItemStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
    }
}
