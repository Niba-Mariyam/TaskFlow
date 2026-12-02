using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/")]
    public class TasksController:ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)=> _taskService = taskService;

        [HttpGet("tasks")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks()=> Ok(await _taskService.GetAllTasksAsync());
        [HttpGet("projects/{projectId}/tasks")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByProject(int projectId)
        {
            var task = await _taskService.GetTasksByProjectAsync(projectId);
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
            var updated =await _taskService.UpdateTaskAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }
        [HttpPatch("tasks/{id}/status")]
        public async Task<IActionResult> UpdateTaskStatus(int id,UpdateTaskStatusDto dto)
        {
            var updated =await _taskService.UpdateTaskStatusAsync(id,dto);
            return updated? NoContent() : NotFound();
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
    }
}
