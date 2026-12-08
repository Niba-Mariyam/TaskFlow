namespace TaskFlow.Api.DTOs
{
    public class ProjectSummaryDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }=string.Empty;
        public int TaskCount { get; set; }
    }
}
