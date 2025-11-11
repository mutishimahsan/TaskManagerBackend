namespace Domain.Entities
{
    public class TaskComment
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; } = null!;

        public int AuthorId { get; set; } 
        public string AuthorName { get; set; } = "";
    }
}
