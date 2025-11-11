using Application.Dtos;

namespace Application.Interfaces
{
    public interface IRoleService
    {
        Task CreateRoleAsync(RoleDto dto);
        Task AssignRoleAsync(AssignRoleDto dto);
        Task<List<RoleDto>> GetRolesByTenantAsync(int tenantId);
    }
}
