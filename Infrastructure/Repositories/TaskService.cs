using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Security.Claims;

namespace Infrastructure.Repositories
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TaskService(AppDbContext context, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task AddCommentAsync(CommentDto dto)
        {
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == dto.TaskItemId);
            if (!taskExists)
                throw new Exception($"Task with ID {dto.TaskItemId} does not exist");

            var comment = new TaskComment
            {
                TaskItemId = dto.TaskItemId,
                Content = dto.Content,
                AuthorId = dto.AuthorId ?? 0,
                AuthorName = dto.AuthorName ?? "Unknown",
                CreateAt = DateTime.UtcNow
            };

            _context.TaskComments.Add(comment);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CommentViewDto>> GetCommentsByTaskIdAsync(int taskId)
        {
            return await _context.TaskComments
                .Where(c => c.TaskItemId == taskId)
                .OrderByDescending(c => c.CreateAt)
                .Select(c => new CommentViewDto
                {
                    Id = c.Id,
                    AuthorName = c.AuthorName,
                    Content = c.Content,
                    CreatedAt = c.CreateAt.ToString("dd MMM yyyy HH:mm")
                })
                .ToListAsync();
        }



        public async Task<int> CreateTaskAsync(CreateTaskDto dto)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == dto.ProjectId);
            if (!projectExists)
            {
                throw new Exception("Specified project does not exist");
            }

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                Status = dto.Status,
                AssigneeId = dto.AssigneeId,
                TenantId = dto.TenantId,
                ProjectId = dto.ProjectId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task.Id;
        }

        public async Task<List<TaskDto>> GetTasksByTenantAsync(int tenantId)
        {
            var role = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var query = _context.Tasks.Where(t => t.TenantId == tenantId);

            if (role == "User" && userId != null)
            {
                query = query.Where(t => t.AssigneeId == int.Parse(userId));
            }

            return await query
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate.ToString("dd MMM yyyy"),
                    Priority = t.Priority,
                    Status = t.Status,
                    AssigneeId = t.AssigneeId,
                    TenantId = t.TenantId
                })
                .ToListAsync();
        }

        public async Task<List<UserDto>> GetUsersByTenantAsync(int tenantId)
        {
            return await _context.Users
                .Where(u => u.TenantId == tenantId)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    RoleName = u.Role.Name
                })
                .ToListAsync();
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) return null;

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate.ToString("dd MMM yyyy"),
                Priority = task.Priority,
                Status = task.Status,
                AssigneeId = task.AssigneeId,
                TenantId = task.TenantId
            };
        }


        public async Task UpdateTaskAsync(UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(dto.Id);
            if (task == null) throw new Exception("Task not found");

            // Get current user's role from claims
            var isUser = _httpContextAccessor.HttpContext?.User.IsInRole("User") ?? false;

            // Prevent users from modifying "Done" tasks
            if (isUser && !string.IsNullOrEmpty(dto.CurrentStatus) && dto.CurrentStatus == "Done")
            {
                throw new InvalidOperationException("Users cannot modify completed tasks");
            }

            if (dto.Title != null) task.Title = dto.Title;
            if (dto.Description != null) task.Description = dto.Description;
            if (!string.IsNullOrEmpty(dto.DueDate) && DateTime.TryParse(dto.DueDate, out var parsedDueDate))
            {
                task.DueDate = parsedDueDate;
            }
            if (dto.Priority != null) task.Priority = dto.Priority;
            if (dto.Status != null) task.Status = dto.Status;
            if (dto.AssigneeId.HasValue) task.AssigneeId = dto.AssigneeId.Value;

            await _context.SaveChangesAsync();
        }

        public async Task UploadAttachmentAsync(AttachmentDto dto)
        {
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == dto.TaskItemId);
            if (!taskExists)
                throw new Exception($"Task with ID {dto.TaskItemId} does not exist.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.File.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var attachment = new TaskAttachment
            {
                FilePath = "/uploads/" + uniqueFileName,
                FileName = dto.File.FileName,
                TaskItemId = dto.TaskItemId
            };

            _context.TaskAttachments.Add(attachment);
            await _context.SaveChangesAsync();
        }

        public async Task<TaskSummaryDto> GetTaskSummaryAsync(int tenantId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.TenantId == tenantId)
                .ToListAsync();

            return new TaskSummaryDto
            {
                ToDo = tasks.Count(t => NormalizeStatus(t.Status) == "todo"),
                InProgress = tasks.Count(t => NormalizeStatus(t.Status) == "inprogress"),
                Done = tasks.Count(t => NormalizeStatus(t.Status) == "done")
            };
        }

        private static string NormalizeStatus(string status)
        {
            return status.ToLower().Replace("-", "").Replace(" ", "");
        }

        public async Task<List<TaskDto>> FilterTasksAsync(int tenantId, string? status, DateTime? dueDate, string? priority, int? assigneeId)
        {
            var query = _context.Tasks.AsQueryable();

            query = query.Where(t => t.TenantId == tenantId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (dueDate.HasValue)
                query = query.Where(t => t.DueDate.Date == dueDate.Value.Date);

            if(!string.IsNullOrEmpty(priority))
                query = query.Where(t => t.Priority == priority);

            if (assigneeId.HasValue)
                query = query.Where(t => t.AssigneeId == assigneeId.Value);

            return await query.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate.ToString("dd MMM yyyy"),
                Priority = t.Priority,
                Status = t.Status,
                AssigneeId = t.AssigneeId,
                TenantId = tenantId
            }).ToListAsync();
        }
    }
}
