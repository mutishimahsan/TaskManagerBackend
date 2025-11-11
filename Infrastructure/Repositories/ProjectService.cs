using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProjectService(AppDbContext context) : IProjectService
    {
        private readonly AppDbContext _context = context;
        public async Task<int> CreateProjectAsync(ProjectDto dto)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TenantId = dto.TenantId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project.Id;
        }

        public async Task<List<ProjectProgressDto>> GetProjectProgressByTenantAsync(int tenantId)
        {
            return await _context.Projects
                .Where(p => p.TenantId == tenantId)
                .Select(p => new ProjectProgressDto
                {
                    ProjectId = p.Id,
                    ProjectName = p.Name,
                    Description = p.Description,
                    TotalTasks = p.Tasks.Count(),
                    CompletedTasks = p.Tasks.Count(t => t.Status == "Done"),
                    Progress = p.Tasks.Any() ?
                                (p.Tasks.Count(t => t.Status == "Done") * 100.0 / p.Tasks.Count()) : 0,

                    Tasks = p.Tasks.Select(t => new TaskDto
                    {
                        Id = t.Id,
                        Title = t.Title,
                        AssigneeId = t.AssigneeId,
                        // add other fields if needed
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<List<ProjectDto>> GetProjectsByTenantAsync(int tenantId)
        {
            return await _context.Projects
                .Where(p => p.TenantId == tenantId)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    TenantId = p.TenantId
                })
                .ToListAsync();
        }


    }
}
