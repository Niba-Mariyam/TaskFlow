using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class CreateCommentDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string CommentTitle { get; set; } = string.Empty;

    }
}
