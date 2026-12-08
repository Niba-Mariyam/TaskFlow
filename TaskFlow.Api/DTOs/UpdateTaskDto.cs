using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class UpdateTaskDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string TaskName { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public byte[] RowVersion { get; set; } = null!;
    }
}
