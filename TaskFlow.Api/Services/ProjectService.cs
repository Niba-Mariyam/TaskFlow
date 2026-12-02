using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(AppDbContext db, ILogger<ProjectService> logger)
        {
            _db = db;
            _logger = logger;
        }

        private static ProjectDto ToDto(Project p) => new ()
        {
            ProjectId = p.ProjectId,
            ProjectName = p.ProjectName,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            ModifiedAt = p.ModifiedAt
        };

        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var project = new Project { ProjectName = dto.ProjectName, Description = dto.Description };
            _db.Projects.Add(project);
            await _db.SaveChangesAsync();
            return ToDto(project);
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var selectedProject = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);
            if (selectedProject != null)
            {
                _db.Projects.Remove(selectedProject);
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _db.Projects.AsNoTracking().ToListAsync();
            return projects.Select(ToDto).ToList();
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int id)
        {
            var project =await  _db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.ProjectId == id);
            return project == null ? null : ToDto(project);
        }

        public async Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            var selectedProject = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);
            if (selectedProject != null)
            {
                selectedProject.ProjectName= dto.ProjectName;
                selectedProject.Description= dto.Description;
                selectedProject.ModifiedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
