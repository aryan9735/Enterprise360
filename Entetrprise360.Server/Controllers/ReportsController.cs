using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Application.Common.Models;
using Entetrprise360.Server.Domain.Enums;
using Entetrprise360.Server.Infrastructure.Data;

namespace Entetrprise360.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ReportsController(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<object>>> GetReportSummary()
    {
        if (_currentUser.IsAdmin)
        {
            var deptStats = await _db.Departments
                .Select(d => new
                {
                    d.Name,
                    d.Code,
                    d.Budget,
                    EmployeeCount = d.Employees.Count,
                    ProjectCount = d.Projects.Count,
                    CompletedTasks = d.Projects.SelectMany(p => p.Tasks).Count(t => t.Status == TaskItemStatus.Completed),
                    PendingTasks = d.Projects.SelectMany(p => p.Tasks).Count(t => t.Status != TaskItemStatus.Completed)
                })
                .ToListAsync();

            var projectHealth = await _db.Projects
                .Select(p => new
                {
                    p.Name,
                    p.Code,
                    Department = p.Department != null ? p.Department.Name : "N/A",
                    p.Status,
                    p.Priority,
                    p.ProgressPercentage,
                    p.Budget,
                    TaskCount = p.Tasks.Count,
                    CompletedTasks = p.Tasks.Count(t => t.Status == TaskItemStatus.Completed)
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.Ok(new { DepartmentStats = deptStats, ProjectHealth = projectHealth }));
        }
        else if (_currentUser.IsManager)
        {
            var deptId = _currentUser.DepartmentId;
            var mgrEmpId = _currentUser.EmployeeId;

            var teamStats = await _db.Employees
                .Where(e => (deptId.HasValue && e.DepartmentId == deptId.Value) || (mgrEmpId.HasValue && e.ManagerId == mgrEmpId.Value))
                .Select(e => new
                {
                    FullName = $"{e.FirstName} {e.LastName}",
                    e.Email,
                    e.Position,
                    TotalTasks = e.AssignedTasks.Count,
                    CompletedTasks = e.AssignedTasks.Count(t => t.Status == TaskItemStatus.Completed),
                    PendingTasks = e.AssignedTasks.Count(t => t.Status != TaskItemStatus.Completed),
                    OverdueTasks = e.AssignedTasks.Count(t => t.DueDate < DateTime.UtcNow && t.Status != TaskItemStatus.Completed)
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.Ok(new { TeamPerformance = teamStats }));
        }
        else
        {
            var empId = _currentUser.EmployeeId;
            if (!empId.HasValue)
            {
                return Ok(ApiResponse<object>.Ok(new { }));
            }

            var myTasks = await _db.Tasks
                .Where(t => t.AssigneeId == empId.Value)
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            return Ok(ApiResponse<object>.Ok(new { TaskDistribution = myTasks }));
        }
    }
}
