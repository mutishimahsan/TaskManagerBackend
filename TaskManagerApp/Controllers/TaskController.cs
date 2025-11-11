using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace TaskManagerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController(ITaskService taskService) : ControllerBase
    {
        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpPost("create")]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);
            dto.TenantId = tenantId;

            var taskId = await taskService.CreateTaskAsync(dto);
            return Ok(new { Message = "Task created", TaskId = taskId });
        }

        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateTask([FromBody] UpdateTaskDto dto)
        {
            try
            {
                await taskService.UpdateTaskAsync(dto);
                return Ok(new { message = "Task updated successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the task" });
            }
        }

        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpGet("tenant/{tenantId}")]
        public async Task<IActionResult> GetTasksByTenant(int tenantId)
        {
            var tasks = await taskService.GetTasksByTenantAsync(tenantId);
            return Ok(tasks);
        }

        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpGet("users-by-tenant")]
        public async Task<IActionResult> GetUsersByTenant()
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);

            var users = await taskService.GetUsersByTenantAsync(tenantId);
            return Ok(users);
        }

        [Authorize]
        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await taskService.GetTaskByIdAsync(id);
            if (task == null)
                return NotFound("Task not found");
            return Ok(task);
        }


        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpPost("comment")]
        public async Task<IActionResult> AddComment([FromBody] CommentDto dto)
        {
            // Get current user from token
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var username = User.FindFirst("username")?.Value ?? "Unknown";

            dto.AuthorId = userId;
            dto.AuthorName = username;

            await taskService.AddCommentAsync(dto);
            return Ok(new { message = "Comment added" });
        }

        [Authorize]
        [HttpGet("comments/{taskId}")]
        public async Task<IActionResult> GetComments(int taskId)
        {
            var comments = await taskService.GetCommentsByTaskIdAsync(taskId);
            return Ok(comments);
        }



        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpPost("upload")]
        public async Task<IActionResult> UploadAttachment([FromForm] AttachmentDto dto)
        {
            await taskService.UploadAttachmentAsync(dto);
            return Ok(new { message = "File uploaded" });
        }

        [Authorize(Roles = "Admin,Manager")] // Only authenticated users can access
        [HttpGet("dashboard-summary")]
        public async Task<IActionResult> GetSummary()
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);
            var summary = await taskService.GetTaskSummaryAsync(tenantId);
            return Ok(summary);
        }

        [Authorize(Roles = "Admin,Manager,User")]
        [HttpGet("filter")]
        public async Task<IActionResult> FilterTasks(
            [FromQuery] string? status,
            [FromQuery] string? dueDate,
            [FromQuery] string? priority,
            [FromQuery] int? assigneeId)
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Override assigneeId from token for Users
            if (userRole == "User")
            {
                assigneeId = userId;
            }


            DateTime? parsedDueDate = null;
            if (!string.IsNullOrEmpty(dueDate) && DateTime.TryParse(dueDate, out var result))
            {
                parsedDueDate = result.Date;
            }

            var tasks = await taskService.FilterTasksAsync(tenantId, status, parsedDueDate, priority, assigneeId);
            return Ok(tasks);
        }
    }
}
