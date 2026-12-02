using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService) => _projectService = projectService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll() => Ok(await _projectService.GetAllProjectsAsync());
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProjectById(int id)
        {
            var project= await _projectService.GetProjectByIdAsync(id);
            return project == null ? NotFound() : Ok(project);
        }
        [HttpPost]
        public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto project)
        {
            var created =await _projectService.CreateProjectAsync(project);
            return CreatedAtAction(nameof(GetProjectById), new { id = created.ProjectId }, created);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProject(int id,UpdateProjectDto project)
        {
            bool updated=await _projectService.UpdateProjectAsync(id,project);
            return updated? NoContent():NotFound();

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProject(int id) 
        {
            bool deleted=await _projectService.DeleteProjectAsync(id);
            return deleted? NoContent():NotFound();
        }

    }
}
