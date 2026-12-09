using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}")]
    public class TasksController:ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)=> _taskService = taskService;

        [HttpGet("tasks")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks()=> Ok(await _taskService.GetAllTasksAsync());
        [HttpGet("projects/{projectId}/tasks")]
        public async Task<ActionResult<PagedResult<TaskDto>>> GetTasksByProject(int projectId, [FromQuery] TaskItemStatus? status, [FromQuery]int page=1, [FromQuery]int pageSize=10)
        {
            var task = await _taskService.GetTasksByProjectAsync(projectId,status,page,pageSize);
            return task == null ? NotFound() : Ok(task);
        }
        [HttpGet("tasks/{id}")]
        public async Task<ActionResult<TaskDto>> GetTaskById(int id)
        {
            var task=await _taskService.GetTaskByIdAsync(id);
            return task == null ? NotFound() : Ok(task);
        }
        [HttpPost("projects/{projectId}/tasks")]
        public async Task<ActionResult<TaskDto>> CreateTask(int projectId,CreateTaskDto dto)
        {
           var created=await _taskService.CreateTaskAsync(projectId,dto);
            return created == null ? NotFound() : CreatedAtAction(nameof(GetTaskById), new { id = created.TaskId }, created);
        }
        [HttpPut("tasks/{id}")]
        public async Task<IActionResult> UpdateTask(int id,UpdateTaskDto dto)
        {
            var result =await _taskService.UpdateTaskAsync(id, dto);
            if (result == UpdateResult.NotFound) return NotFound();
            if (result == UpdateResult.Conflict)
                return Problem(statusCode: 409, title: "Conflict", detail: "The task was changed by someone else.Reload and try again");
            return NoContent();
        }
        [HttpPatch("tasks/{id}/status")]
        public async Task<IActionResult> UpdateTaskStatus(int id,UpdateTaskStatusDto dto)
        {
            var updated =await _taskService.UpdateTaskStatusAsync(id,dto);
            return updated? NoContent() : NotFound();
        }
        [HttpPatch("projects/{projectId}/tasks/complete")]
        public async Task<ActionResult> CompleteAllTask(int projectId)
        {
            var result=await _taskService.CompleteAllTaskAsync(projectId);
            return result == null ? NotFound() : Ok(new {UpdatedCount=result});
        }
        [HttpDelete("tasks/{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted=await _taskService.DeleteTaskAsync(id);
            return deleted?NoContent() : NotFound();
        }
        //[HttpGet("tasks/error")]
        //public IActionResult TestError()
        //{
        //    throw new Exception("Test exception from task flow ");
        //}
        [HttpPost("tasks/{taskId}/labels")]
        public async Task<ActionResult<IEnumerable<LabelDto>>> AddLabels(int taskId,AddLabelDto dto)
        {
            var result=await _taskService.AddLabelAsync(taskId,dto);
            return result == null ? NotFound() : Ok(result);
        }
        [HttpGet("tasks/{taskId}/labels")]
        public async Task<ActionResult<IEnumerable<LabelDto>>> GetLabels(int taskId)
        {
            var result = await _taskService.GetLabelAsync(taskId);
            return result == null ? NotFound() : Ok(result);
        }
    }
}
