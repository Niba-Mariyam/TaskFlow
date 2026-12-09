using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<TaskService> _logger;
        private readonly PaginationOptions _paginationOptions;
        public TaskService(AppDbContext db, ILogger<TaskService> logger,IOptions<PaginationOptions> paginationOptions)
        {
            _db = db;
            _logger = logger;
            _paginationOptions = paginationOptions.Value;
        }
        private static TaskDto ToDto(TaskItem t) => new TaskDto()
        {
            TaskId=t.TaskItemId,
            TaskName=t.TaskName,
            Description=t.Description,
            ProjectId=t.ProjectId,
            Status=t.Status,
            CreatedAt=t.CreatedAt,
            ModifiedAt=t.ModifiedAt,
            RowVersion=t.RowVersion
        };

        public async Task<IEnumerable<LabelDto>?> AddLabelAsync(int taskId, AddLabelDto dto)
        {
           var task=await _db.TaskItems
                .Include(t=>t.Labels)
                .FirstOrDefaultAsync(t=>t.TaskItemId==taskId);//eager loading
            if (task == null) return null;

            var name = dto.Name.Trim();
            var label = await _db.Labels.FirstOrDefaultAsync(l => l.Name == name) ??
                     new Label { Name = name };

            if (!task.Labels.Any(l => l.Name == name))
                task.Labels.Add(label);

            await _db.SaveChangesAsync();
            return task.Labels.Select(l => new LabelDto { LabelId = l.LabelId, Name = l.Name }).ToList();
        }

        public async Task<int?> CompleteAllTaskAsync(int projectId)
        {
            var projectExits = await _db.Projects.AnyAsync(p => p.ProjectId == projectId);
            if (!projectExits) return null;

            return await _db.TaskItems
                .Where(t => t.ProjectId == projectId && t.Status != TaskItemStatus.Done)
                .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.Status, TaskItemStatus.Done)
                .SetProperty(t => t.ModifiedAt, DateTime.UtcNow));
        }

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
                //_db.TaskItems.Remove(selectedTask);
                selectedTask.IsDeleted= true;
                selectedTask.ModifiedAt = DateTime.UtcNow;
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

        public async Task<IEnumerable<LabelDto>?> GetLabelAsync(int taskId)
        {
            var task=await _db.TaskItems.FirstOrDefaultAsync(t=>t.TaskItemId== taskId);
            if (task == null) return null;

            await _db.Entry(task).Collection(t => t.Labels).LoadAsync();//explicit loading

            return task.Labels.Select(l=>new LabelDto { LabelId=l.LabelId,Name=l.Name});
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId)
        {
            var selectedtask= await _db.TaskItems.AsNoTracking().FirstOrDefaultAsync(t => t.TaskItemId == taskId);
            return selectedtask==null?null: ToDto(selectedtask);
        }

        public async Task<PagedResult<TaskDto>?> GetTasksByProjectAsync(int projectId,TaskItemStatus? status,int page,int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, _paginationOptions.MaxPageSize);

            var selectedProject = await _db.Projects.AnyAsync(p => p.ProjectId == projectId);
            if(!selectedProject) return null;

            var query= _db.TaskItems.AsNoTracking().Where(t=>t.ProjectId == projectId);
            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);
            int totalCount=await query.CountAsync();
            var tasks=await query
                .OrderBy(t=>t.TaskItemId)
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .ToListAsync();
            return new PagedResult<TaskDto>()
            {
                Items = tasks.Select(ToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UpdateResult> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var selectedTask = await _db.TaskItems.FirstOrDefaultAsync(t => t.TaskItemId == id);
            if (selectedTask == null)
            {
                _logger.LogWarning("Cannot update, task {TaskId} not found", id);
                return UpdateResult.NotFound;
            }
            _db.Entry(selectedTask).Property(t => t.RowVersion).OriginalValue = dto.RowVersion;
            selectedTask.TaskName = dto.TaskName;
            selectedTask.Description= dto.Description;
            selectedTask.ModifiedAt = DateTime.UtcNow;
            try 
            { 
                await _db.SaveChangesAsync();
                _logger.LogInformation("task {TaskId} updated", id);
            }
            catch (DbUpdateConcurrencyException)
            {
                 _logger.LogWarning("db update conflict occured");
                return UpdateResult.Conflict;

            }
            return UpdateResult.Success;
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
