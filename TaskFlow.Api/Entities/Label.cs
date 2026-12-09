namespace TaskFlow.Api.Entities
{
    public class Label
    {
        public int LabelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<TaskItem> TaskItems { get; set; } = new();
    }
}
