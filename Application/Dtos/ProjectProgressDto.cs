namespace Application.Dtos
{
    public class ProjectProgressDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double Progress { get; set; }

        public List<TaskDto> Tasks { get; set; } = new();
    }
}
