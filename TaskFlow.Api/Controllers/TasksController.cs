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
        public ActionResult<IEnumerable<TaskDto>> GetAllTasks()=> Ok(_taskService.GetAllTasks());
        [HttpGet("projects/{projectId}/tasks")]
        public ActionResult<IEnumerable<TaskDto>> GetTasksByProject(int projectId)
        {
            var task = _taskService.GetTasksByProject(projectId);
            return task == null ? NotFound() : Ok(task);
        }
        [HttpGet("tasks/{id}")]
        public ActionResult<TaskDto> GetTaskById(int id)
        {
            var task= _taskService.GetTaskById(id);
            return task == null ? NotFound() : Ok(task);
        }
        [HttpPost("projects/{projectId}/tasks")]
        public ActionResult<TaskDto> CreateTask(int projectId,CreateTaskDto dto)
        {
           var created= _taskService.CreateTask(projectId,dto);
            return created == null ? NotFound() : CreatedAtAction(nameof(GetTaskById), new { id = created.TaskId }, created);
        }
        [HttpPut("tasks/{id}")]
        public IActionResult UpdateTask(int id,UpdateTaskDto dto)
        {
            var updated = _taskService.UpdateTask(id, dto);
            return updated ? NoContent() : NotFound();
        }
        [HttpPatch("tasks/{id}")]
        public IActionResult UpdateTaskStatus(int id,UpdateTaskStatusDto dto)
        {
            var updated = _taskService.UpdateTaskStatus(id,dto);
            return updated? NoContent() : NotFound();
        }
        [HttpDelete("tasks/{id}")]
        public IActionResult DeleteTask(int id)
        {
            var deleted= _taskService.DeleteTask(id);
            return deleted?NoContent() : NotFound();
        }
        //[HttpGet("tasks/error")]
        //public IActionResult TestError()
        //{
        //    throw new Exception("Test exception from task flow ");
        //}
    }
}
