using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class ProjectDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
    public class CreateProjectDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string ProjectName { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
    }
    public class UpdateProjectDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string ProjectName { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
    }
}
