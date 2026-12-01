using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs
{
    public class UpdateCommentStatusDto
    {
        [EnumDataType(typeof(CommentStatus))]
        public CommentStatus Status { get; set; }
    }
}
