using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<TaskService> _logger;
        public TaskService(AppDbContext db, ILogger<TaskService> logger)
        {
            _db = db;
            _logger = logger;
        }
        private static TaskDto ToDto(TaskItem t) => new TaskDto()
        {
            TaskId=t.TaskItemId,
            TaskName=t.TaskName,
            Description=t.Description,
            ProjectId=t.ProjectId,
            Status=t.Status,
            CreatedAt=t.CreatedAt,
            ModifiedAt=t.ModifiedAt
        };
        public async Task<TaskDto?> CreateTaskAsync(int projectId, CreateTaskDto dto)
        {
            var selectedProject = await _db.Projects.AnyAsync(p => p.ProjectId == projectId);
            if (!selectedProject)
            {
                _logger.LogWarning("Cannot create task:project {ProjectId} not found", projectId);
                return null;
            }
            var created = new TaskItem()
            {
                TaskName = dto.TaskName,
                Description = dto.Description,
                Status = TaskItemStatus.Todo,
                ProjectId = projectId,
            };
            _db.TaskItems.Add(created);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created task for project {ProjectId}", projectId);
            return ToDto(created);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var selectedTask = await _db.TaskItems.FirstOrDefaultAsync(t => t.TaskItemId == id);
            if (selectedTask != null)
            {
                _db.TaskItems.Remove(selectedTask);
                await _db.SaveChangesAsync();
                _logger.LogInformation("Task {TaskId} deleted", id);
                return true;
            }
            _logger.LogWarning("Cannot delete, task {TaskId} not found", id);
            return false;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks= await _db.TaskItems.AsNoTracking().ToListAsync();
            return tasks.Select(ToDto).ToList();
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId)
        {
            var selectedtask= await _db.TaskItems.AsNoTracking().FirstOrDefaultAsync(t => t.TaskItemId == taskId);
            return selectedtask==null?null: ToDto(selectedtask);
        }

        public async Task<IEnumerable<TaskDto>?> GetTasksByProjectAsync(int projectId)
        {
            var selectedProject = await _db.Projects.AnyAsync(p => p.ProjectId == projectId);
            if(!selectedProject) return null;

            var selectedTasks=await _db.TaskItems.AsNoTracking().Where(t=>t.ProjectId == projectId).ToListAsync();
            return selectedTasks.Select(ToDto).ToList();
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var selectedTask = await _db.TaskItems.FirstOrDefaultAsync(t => t.TaskItemId == id);
            if (selectedTask == null)
            {
                _logger.LogWarning("Cannot update, task {TaskId} not found", id);
                return false;
            }
            selectedTask.TaskName = dto.TaskName;
            selectedTask.Description= dto.Description;
            selectedTask.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            _logger.LogInformation("task {TaskId} updated", id);
            return true;
        }

        public async Task<bool> UpdateTaskStatusAsync(int id, UpdateTaskStatusDto status)
        {

            var selectedTask = await _db.TaskItems.FirstOrDefaultAsync(t => t.TaskItemId == id);
            if (selectedTask == null)
            {
                _logger.LogWarning("cannot update status , task {TaskId} not found", id);
                return false;
            }
            selectedTask.Status = status.Status;
            selectedTask.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            _logger.LogInformation("task {TaskId} status updated", id);
            return true;
        }
    }
}
