using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<IEnumerable<TaskDto>?> GetTasksByProjectAsync(int projectId);
        Task<TaskDto?> GetTaskByIdAsync(int taskId);
        Task<TaskDto?> CreateTaskAsync(int projectId, CreateTaskDto dto);
        Task<bool> UpdateTaskAsync(int id,UpdateTaskDto dto);
        Task<bool> UpdateTaskStatusAsync(int id,UpdateTaskStatusDto status);
        Task<bool> DeleteTaskAsync(int id);
    }
}
