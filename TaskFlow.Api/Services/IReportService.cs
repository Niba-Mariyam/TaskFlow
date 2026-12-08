using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public interface IReportService
    {
        Task<IEnumerable<ProjectReportDto>> GetProjectReportAsync(int minTasks);
    }
}
