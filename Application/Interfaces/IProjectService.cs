using Application.Dtos;

namespace Application.Interfaces
{
    public interface IProjectService
    {
        Task<int> CreateProjectAsync(ProjectDto dto);
        Task<List<ProjectProgressDto>> GetProjectProgressByTenantAsync(int tenantId);
        Task<List<ProjectDto>> GetProjectsByTenantAsync(int tenantId);

    }
}
