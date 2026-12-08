using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/")]
    public class ProjectReportController:ControllerBase
    {
        private readonly IReportService _reportService;
        public ProjectReportController(IReportService reportService)=> _reportService= reportService;
        
        [HttpGet("get/reports/project")]
        public async Task<ActionResult<IEnumerable<ProjectReportDto>>> GetProjectReport([FromQuery]int minTasks=0) 
        {
            var result = await _reportService.GetProjectReportAsync(minTasks);
            return Ok(result);
        }
    }
}
