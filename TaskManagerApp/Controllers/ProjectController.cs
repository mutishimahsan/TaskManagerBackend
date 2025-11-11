using Application.Dtos;
using Application.Interfaces;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController(IProjectService projectService) : ControllerBase
    {
        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateProject([FromBody] ProjectDto dto)
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);

            dto.TenantId = tenantId;

            var projectId = await projectService.CreateProjectAsync(dto);
            return Ok(new { Message = "Project created", ProjectId = projectId });
        }

        [Authorize]
        [HttpGet("progress")]
        public async Task<IActionResult> GetProjectProgress()
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);
            var progress = await projectService.GetProjectProgressByTenantAsync(tenantId);
            return Ok(progress);
        }

        [Authorize]
        [HttpGet("tenant-projects")]
        public async Task<IActionResult> GetProjectsByTenant()
        {
            var tenantId = int.Parse(User.FindFirst("tenantId")!.Value);
            var projects = await projectService.GetProjectsByTenantAsync(tenantId);
            return Ok(projects);
        }

    }
}
