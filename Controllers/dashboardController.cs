using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Team_Tasks_Dashboard.Models; // Asegúrate que este sea tu namespace

namespace Team_Tasks_Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class dashboardController : ControllerBase
    {

        private readonly TeamTasksSampleContext _context;

        public dashboardController(TeamTasksSampleContext context)
        {
            _context = context;
        }

        [HttpGet("developer-workload")]
        public async Task<IActionResult> GetDeveloperWorkload()
        {
            var workload = await _context.Developers
                .Where(d => d.IsActive == true)
                .Select(d => new
                {
                    FullName = d.FirstName + " " + d.LastName,
                    ActiveTasks = d.Tasks.Count(t => t.Status != "Completed"),
                    TotalComplexity = d.Tasks.Where(t => t.Status != "Completed").Sum(t => (int?)t.EstimatedComplexity) ?? 0
                }).ToListAsync();

            return Ok(workload);
        }

        [HttpGet("project-health")]
        public async Task<IActionResult> GetProjectHealth()
        {
            var health = await _context.Projects
                .Select(p => new
                {
                    ProjectName = p.Name,
                    ProgressPercentage = p.Tasks.Any()
                        ? (p.Tasks.Count(t => t.Status == "Completed") * 100) / p.Tasks.Count()
                        : 0,
                    IsAtRisk = p.Tasks.Any(t => t.Status == "Blocked")
                }).ToListAsync();

            return Ok(health);
        }

        [HttpGet("developer-delay-risk")]
        public async Task<IActionResult> GetDelayRisk()
        {
            // Convertimos la fecha de hoy a DateOnly
            var today = DateOnly.FromDateTime(DateTime.Today);

            var riskReport = await _context.Developers
                .Where(d => d.IsActive == true)
                .Select(d => new
                {
                    Developer = d.FirstName + " " + d.LastName,
                    HighRiskTasks = d.Tasks.Count(t =>
                        t.Status != "Completed" &&
                        t.Priority == "High" &&
                        t.DueDate < today.AddDays(2)),
                    RiskLevel = d.Tasks.Any(t => t.Status != "Completed" && t.DueDate < today) ? "Critical" : "Normal"
                }).ToListAsync();

            return Ok(riskReport);
        }
    }
}
