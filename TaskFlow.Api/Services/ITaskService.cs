using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskDto> GetAllTasks();
        IEnumerable<TaskDto>? GetTasksByProject(int projectId);
        TaskDto? GetTaskById(int taskId);
        TaskDto? CreateTask(int id,CreateTaskDto dto);
        bool UpdateTask(int id,UpdateTaskDto dto);
        bool UpdateTaskStatus(int id,UpdateTaskStatusDto status);
        bool DeleteTask(int id);
    }
}
