using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs
{
    public class UpdateTaskStatusDto
    {
        [EnumDataType(typeof(TaskItemStatus))]
        public TaskItemStatus Status { get; set; }
    }
}
