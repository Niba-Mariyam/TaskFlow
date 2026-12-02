using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services
{
    public class InMemoryTaskService //ITaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;
        //private readonly IProjectService _projectService;
        private readonly ILogger<InMemoryTaskService> _logger;
        //public InMemoryTaskService( projectService, ILogger<InMemoryTaskService> logger)
        //{
        //    //_projectService = projectService;
        //    _logger = logger;
        //}
        private static TaskDto ToDto(TaskItem t) => new TaskDto()
        {
            TaskId = t.TaskItemId,
            TaskName = t.TaskName,
            Description = t.Description,
            ProjectId = t.ProjectId,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            ModifiedAt = t.ModifiedAt

        };
        public TaskDto? CreateTask(int projectId, CreateTaskDto dto)
        {
            //if (_projectService.GetProjectById(projectId) == null)
            //{
            //    _logger.LogWarning("Cannot create task:project {ProjectId} not found", projectId);
            //    return null;
            //}
            var created = new TaskItem()
            {
                TaskItemId = _nextId++,
                TaskName = dto.TaskName,
                Description = dto.Description,
                ProjectId = projectId,
                Status = TaskItemStatus.Todo
            };
            _tasks.Add(created);
            _logger.LogInformation("Created Task {TaskId} in project {ProjectId}", created.TaskItemId, projectId);
            return ToDto(created);
        }
        public bool DeleteTask(int id)
        {
            var selectedtask= _tasks.FirstOrDefault(t=>t.TaskItemId==id);
            if (selectedtask != null) 
            { 
                _tasks.Remove(selectedtask);
                return true;
            }
            return false;
        }
        public IEnumerable<TaskDto> GetAllTasks()=> _tasks.Select(ToDto).ToList();
        public TaskDto? GetTaskById(int taskId)=> _tasks.Where(t=>t.TaskItemId== taskId).Select(ToDto).FirstOrDefault();
        public IEnumerable<TaskDto>? GetTasksByProject(int projectId) 
        {
            //if (_projectService.GetProjectById(projectId) == null) return null;
            return _tasks.Where(t => t.ProjectId == projectId).Select(ToDto).ToList();
        }  

        public bool UpdateTask(int id, UpdateTaskDto dto)
        {
            var selectedTask= _tasks.FirstOrDefault(t=>t.TaskItemId==id);
            if (selectedTask != null)
            {
                selectedTask.TaskName= dto.TaskName;
                selectedTask.Description= dto.Description;
                selectedTask.ModifiedAt= DateTime.UtcNow;
                return true;
            }
            return false;
        }
        public bool UpdateTaskStatus(int id, UpdateTaskStatusDto dto)
        {
            var selectedTask = _tasks.FirstOrDefault(t=>t.TaskItemId==id);
            if (selectedTask != null)
            {
                selectedTask.Status= dto.Status;
                selectedTask.ModifiedAt= DateTime.UtcNow;
                return true;
            }
            return false;
        }
    }
}
