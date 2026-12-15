using System.ComponentModel.DataAnnotations;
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
    public class CreateTaskDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string TaskName { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
    }
    public class UpdateTaskDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string TaskName { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public byte[] RowVersion { get; set; } = null!;
    }
    public class UpdateTaskStatusDto
    {
        [EnumDataType(typeof(TaskItemStatus))]
        public TaskItemStatus Status { get; set; }
    }
}
