using Application.Dtos;

namespace Application.Interfaces
{
    public interface ITaskService
    {
        Task<int> CreateTaskAsync(CreateTaskDto dto);
        Task UpdateTaskAsync(UpdateTaskDto dto);
        Task<List<TaskDto>> GetTasksByTenantAsync(int tenantId);
        Task<List<UserDto>> GetUsersByTenantAsync(int tenantId);
        Task<TaskDto?> GetTaskByIdAsync(int taskId);
        Task AddCommentAsync(CommentDto dto);
        Task<List<CommentViewDto>> GetCommentsByTaskIdAsync(int taskId);
        Task UploadAttachmentAsync(AttachmentDto dto);
        Task<TaskSummaryDto> GetTaskSummaryAsync(int tenantId);
        Task<List<TaskDto>> FilterTasksAsync(int tenantId, string? status, DateTime? dueDate, string? priority, int? assigneeId);
    }
}
