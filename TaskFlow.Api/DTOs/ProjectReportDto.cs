namespace TaskFlow.Api.DTOs
{
    public class ProjectReportDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int DoneTasks { get; set; }
    }
}
