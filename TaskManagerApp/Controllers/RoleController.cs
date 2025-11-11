using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RoleController(IRoleService roleService) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto dto)
        {
            await roleService.CreateRoleAsync(dto);
            return Ok("Role created");
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            await roleService.AssignRoleAsync(dto);
            return Ok(new { message = "Role assigned" });
        }

        [HttpGet("tenant/{tenantId}")]
        public async Task<IActionResult> GetRolesByTenant(int tenantId)
        {
            var roles = await roleService.GetRolesByTenantAsync(tenantId);
            return Ok(roles);
        }
    }
}
