namespace Application.Dtos
{
    public class UpdateTaskDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? DueDate { get; set; }
        public string? Priority { get; set; }
        public string? Status { get; set; }

        public int? AssigneeId { get; set; }

        public string? CurrentStatus { get; set; }
    }
}
