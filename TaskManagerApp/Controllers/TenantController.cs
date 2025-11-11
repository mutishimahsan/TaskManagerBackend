using Application.Dtos;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController(AppDbContext context) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("create-tenant")]
        public async Task<IActionResult> CreateTenant([FromBody] TenantDto tenantDto)
        {
            var tenant = new Tenant
            {
                Name = tenantDto.Name,
            };

            context.Tenants.Add(tenant);
            await context.SaveChangesAsync();

            return Ok(tenant);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("tenants")]
        public IActionResult GetAllTenants()
        {
            var tenants = context.Tenants.ToList();
            return Ok(tenants);
        }
    }
}
