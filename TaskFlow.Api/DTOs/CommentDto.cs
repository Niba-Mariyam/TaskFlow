using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public string CommentTitle { get; set; } = string.Empty;
        public int TaskId { get; set; }
        public CommentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
    public class CreateCommentDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string CommentTitle { get; set; } = string.Empty;

    }
    public class UpdateCommentStatusDto
    {
        [EnumDataType(typeof(CommentStatus))]
        public CommentStatus Status { get; set; }
    }
}
