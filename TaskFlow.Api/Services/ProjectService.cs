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

        public async Task<ProjectDetailsDto> GetProjectDetailsAsync(int id)
        {
            var project = await _db.Projects
                .AsNoTracking()
                .Include(p => p.TaskItems)
                .ThenInclude(t => t.Comments)
                .FirstOrDefaultAsync(p => p.ProjectId == id);
            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found", id);
                return null;
            }

            return new ProjectDetailsDto
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                Tasks = project.TaskItems.Select(t => new TaskWithCommentsDto
                {
                    TaskItemId = t.TaskItemId,
                    TaskName = t.TaskName,
                    Status = t.Status,
                    Comments = t.Comments.Select(c => new CommentDto
                    {
                        CommentId = c.CommentId,
                        CommentTitle = c.CommentTitle,
                        Status = c.CommentStatus

                    }).ToList()
                }).ToList()
            };
        }

        public async Task<IEnumerable<ProjectSummaryDto>> GetProjectSummaryAsync()
        {
            //N+1 problem
            //var projects = await _db.Projects.AsNoTracking().ToListAsync();
            //var result = new List<ProjectSummaryDto>();
            //foreach(var p in projects)
            //{
            //    var taskCount = await _db.TaskItems.CountAsync(t => t.ProjectId == p.ProjectId);
            //    result.Add(new ProjectSummaryDto() { ProjectId= p.ProjectId,ProjectName= p.ProjectName ,TaskCount=taskCount});
            //}

            //N+1 problem fix using Include
            //var projects = await _db.Projects.AsNoTracking().Include(t => t.TaskItems).ToListAsync();
            //return projects.Select(p=>new ProjectSummaryDto(){
            //    ProjectId=p.ProjectId,
            //    ProjectName=p.ProjectName,
            //    TaskCount=p.TaskItems.Count
            //}).ToList();

            //N+1 probelm fix using Select projection(Recommended)
            return await _db.Projects.AsNoTracking().Select(p=>new ProjectSummaryDto()
            {
                ProjectId=p.ProjectId,ProjectName=p.ProjectName,TaskCount=p.TaskItems.Count
            }).ToListAsync();
        }

        public async Task<bool> MergeProjectsAsync(int sourceId, int targetId)
        {
            var sourceProjectsExists=await _db.Projects.AnyAsync(p=>p.ProjectId == sourceId);
            if (!sourceProjectsExists) return false;
            var targetProjectsExists = await _db.Projects.AnyAsync(p => p.ProjectId == targetId);
            if (!targetProjectsExists) return false;
            var strategy = _db.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync();
                try
                {
                    await _db.TaskItems.IgnoreQueryFilters()
                        .Where(t => t.ProjectId == sourceId)
                        .ExecuteUpdateAsync(s => s.SetProperty(t => t.ProjectId, targetId));
                    var sourceProject = await _db.Projects.FirstAsync(p => p.ProjectId == sourceId);
                    _db.Projects.Remove(sourceProject);
                    await _db.SaveChangesAsync();

                    await tx.CommitAsync();
                    return true;
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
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
