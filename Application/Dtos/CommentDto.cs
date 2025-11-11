namespace Application.Dtos
{
    public class CommentDto
    {
        public int TaskItemId { get; set; }
        public string Content { get; set; } = string.Empty;

        public int? AuthorId { get; set; }
        public string? AuthorName { get; set; }
    }
}
