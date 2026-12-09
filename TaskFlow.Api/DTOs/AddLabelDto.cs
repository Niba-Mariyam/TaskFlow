using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class AddLabelDto
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }
}
