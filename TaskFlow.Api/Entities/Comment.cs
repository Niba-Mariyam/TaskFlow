namespace TaskFlow.Api.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public  string CommentTitle { get; set; }=string.Empty;
        public CommentStatus CommentStatus { get; set; }
        public int TaskItemId { get; set; }
        public int AuthorId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
        public TaskItem TaskItem { get; set; } = null!;
    }
}
