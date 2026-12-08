using Dapper;
using Microsoft.Data.SqlClient;
using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public class ReportService : IReportService
    {
        private string _connectionString { get; set; }
        public ReportService(IConfiguration configuration)
            => _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<ProjectReportDto>> GetProjectReportAsync(int minTasks)
        {
            const string query= @"
                 SELECT P.ProjectId,P.ProjectName,
                        COUNT(T.TaskItemId) as TotalTasks,
                        SUM( CASE WHEN T.STATUS=2 THEN 1 ELSE 0 END) as DoneTasks
                 FROM Projects P left join TaskItems T
                 ON P.ProjectId=T.ProjectId and T.IsDeleted=0
                 GROUP BY P.ProjectId, P.ProjectName
                 HAVING COUNT(T.TaskItemId)>=@MinTasks";
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<ProjectReportDto>(query, new { MinTasks = minTasks });
        }
    }
}
