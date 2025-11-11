using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RoleService(AppDbContext context) : IRoleService
    {
        public async Task AssignRoleAsync(AssignRoleDto dto)
        {
            var user = await context.Users.FindAsync(dto.UserId);
            if (user == null) throw new Exception("User not found");

            var role = await context.Roles.FindAsync(dto.RoleId);
            if (role == null) throw new Exception("Role not found");

            user.RoleId = role.Id;
            await context.SaveChangesAsync();
        }

        public async Task CreateRoleAsync(RoleDto dto)
        {
            if (await context.Roles.AnyAsync(r => r.Name == dto.Name && r.TenantId == dto.TenantId))
                throw new Exception("Role already exists for this tenant");

            var role = new Role
            {
                Name = dto.Name,
                TenantId = dto.TenantId
            };

            context.Roles.Add(role);
            await context.SaveChangesAsync();
        }

        public async Task<List<RoleDto>> GetRolesByTenantAsync(int tenantId)
        {
            return await context.Roles
                .Where(r => r.TenantId == tenantId)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    TenantId = r.TenantId
                }).ToListAsync();
        }
    }
}
