using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [Authorize]
    [ApiController]
    [ApiVersion("1.0",Deprecated =true)]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService) => _projectService = projectService;

        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll() => Ok(await _projectService.GetAllProjectsAsync());
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProjectById(int id)
        {
            var project= await _projectService.GetProjectByIdAsync(id);
            return project == null ? NotFound() : Ok(project);
        }
        [HttpGet]
        [MapToApiVersion("2.0")]
        public async Task<ActionResult<IEnumerable<ProjectSummaryDto>>> GetAllV2()
        {
            return Ok(await _projectService.GetProjectSummaryAsync());
        }
        [HttpPost]
        public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto project)
        {
            var created =await _projectService.CreateProjectAsync(project);
            return CreatedAtAction(nameof(GetProjectById), new { id = created.ProjectId }, created);
        }
        [HttpPost("{sourceId}/merge/{targetId}")]
        public async Task<IActionResult> MergeProjectAsync(int sourceId,int targetId)
        {
            if (sourceId == targetId) return BadRequest();
            var result=await _projectService.MergeProjectsAsync(sourceId, targetId);
            return result ? Ok() : NotFound();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProject(int id,UpdateProjectDto project)
        {
            bool updated=await _projectService.UpdateProjectAsync(id,project);
            return updated? NoContent():NotFound();

        }
        [Authorize(Roles =nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProject(int id) 
        {
            bool deleted=await _projectService.DeleteProjectAsync(id);
            return deleted? NoContent():NotFound();
        }
        [HttpGet("{id}/details")]
        public async Task<ActionResult<ProjectDetailsDto>> GetDetails(int id)
        {
            var result = await _projectService.GetProjectDetailsAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

    }
}
