using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<PagedResult<TaskDto>?> GetTasksByProjectAsync(int projectId,TaskItemStatus? status,int page,int pageSize);
        Task<TaskDto?> GetTaskByIdAsync(int taskId);
        Task<TaskDto?> CreateTaskAsync(int projectId, CreateTaskDto dto);
        Task<UpdateResult> UpdateTaskAsync(int id,UpdateTaskDto dto);
        Task<bool> UpdateTaskStatusAsync(int id,UpdateTaskStatusDto status);
        Task<bool> DeleteTaskAsync(int id);
        Task<int?> CompleteAllTaskAsync(int projectId);
        Task<IEnumerable<LabelDto>?> AddLabelAsync(int taskId, AddLabelDto dto);
        Task<IEnumerable<LabelDto>?> GetLabelAsync(int taskId);
    }
}
