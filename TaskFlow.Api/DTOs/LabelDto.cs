using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class LabelDto
    {
        public int LabelId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class AddLabelDto
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }
}
