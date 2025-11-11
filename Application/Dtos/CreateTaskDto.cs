namespace Application.Dtos
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = "Medium";
        public string Status { get; set; } = "Pending";

        public int AssigneeId { get; set; }
        public int TenantId { get; set; }
        public int ProjectId { get; set; }
    }
}
