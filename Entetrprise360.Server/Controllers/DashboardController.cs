using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Application.Common.Models;
using Entetrprise360.Server.Application.DTOs;
using Entetrprise360.Server.Domain.Enums;
using Entetrprise360.Server.Infrastructure.Data;

namespace Entetrprise360.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public DashboardController(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("admin")]
    public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> GetAdminDashboard()
    {
        var totalEmployees = await _db.Employees.CountAsync();
        var activeEmployees = await _db.Employees.CountAsync(e => e.Status == EmployeeStatus.Active);
        var totalDepartments = await _db.Departments.CountAsync();
        var totalProjects = await _db.Projects.CountAsync();
        var activeProjects = await _db.Projects.CountAsync(p => p.Status == ProjectStatus.Active);
        var totalTasks = await _db.Tasks.CountAsync();
        var pendingTasks = await _db.Tasks.CountAsync(t => t.Status != TaskItemStatus.Completed);
        var completedTasks = await _db.Tasks.CountAsync(t => t.Status == TaskItemStatus.Completed);
        var upcomingMeetings = await _db.Meetings.CountAsync(m => m.StartTime >= DateTime.UtcNow && m.Status == MeetingStatus.Scheduled);
        var totalDocuments = await _db.Documents.CountAsync();

        var recentLogs = await _db.AuditLogs
            .OrderByDescending(l => l.Timestamp)
            .Take(6)
            .ToListAsync();

        var recentActivities = recentLogs.Select(l => new RecentActivityItemDto
        {
            Title = l.Action.Replace("_", " "),
            Description = $"{l.UserEmail}: {l.Details ?? l.EntityName}",
            Timestamp = l.Timestamp,
            TimeAgo = GetTimeAgo(l.Timestamp),
            Type = l.Action.Contains("FAIL") ? "danger" : l.Action.Contains("CREATE") ? "success" : "info"
        }).ToList();

        var departmentWorkloads = await _db.Departments
            .Select(d => new DepartmentWorkloadDto
            {
                DepartmentName = d.Name,
                EmployeeCount = d.Employees.Count,
                ActiveProjectsCount = d.Projects.Count(p => p.Status == ProjectStatus.Active),
                PendingTasksCount = d.Projects.SelectMany(p => p.Tasks).Count(t => t.Status != TaskItemStatus.Completed)
            })
            .ToListAsync();

        var projectStatusCounts = await _db.Projects
            .GroupBy(p => p.Status)
            .Select(g => new ProjectStatusCountDto
            {
                Status = g.Key.ToString(),
                Count = g.Count()
            })
            .ToListAsync();

        var dashboard = new AdminDashboardDto
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            TotalDepartments = totalDepartments,
            TotalProjects = totalProjects,
            ActiveProjects = activeProjects,
            TotalTasks = totalTasks,
            PendingTasks = pendingTasks,
            CompletedTasks = completedTasks,
            UpcomingMeetings = upcomingMeetings,
            TotalDocuments = totalDocuments,
            RecentActivities = recentActivities,
            DepartmentWorkloads = departmentWorkloads,
            ProjectStatusCounts = projectStatusCounts
        };

        return Ok(ApiResponse<AdminDashboardDto>.Ok(dashboard));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpGet("manager")]
    public async Task<ActionResult<ApiResponse<ManagerDashboardDto>>> GetManagerDashboard()
    {
        var managerEmpId = _currentUser.EmployeeId;
        var deptId = _currentUser.DepartmentId;

        // Find manager's managed projects and department
        var dept = deptId.HasValue ? await _db.Departments.FindAsync(deptId.Value) : null;
        var deptName = dept?.Name ?? "Managed Unit";

        var teamQuery = _db.Employees.AsQueryable();
        if (deptId.HasValue)
        {
            teamQuery = teamQuery.Where(e => e.DepartmentId == deptId.Value);
        }
        else if (managerEmpId.HasValue)
        {
            teamQuery = teamQuery.Where(e => e.ManagerId == managerEmpId.Value);
        }

        var teamMembers = await teamQuery
            .Include(e => e.Department)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                UserId = e.UserId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                Position = e.Position,
                HireDate = e.HireDate,
                Status = e.Status,
                Location = e.Location,
                Skills = e.Skills,
                ActiveProjectsCount = e.ProjectMemberships.Count(pm => pm.Project!.Status == ProjectStatus.Active),
                PendingTasksCount = e.AssignedTasks.Count(t => t.Status != TaskItemStatus.Completed)
            })
            .ToListAsync();

        var projectsQuery = _db.Projects.AsQueryable();
        if (managerEmpId.HasValue)
        {
            projectsQuery = projectsQuery.Where(p => p.ManagerId == managerEmpId.Value || (deptId.HasValue && p.DepartmentId == deptId.Value));
        }

        var managedProjects = await projectsQuery
            .Include(p => p.Department)
            .Include(p => p.Tasks)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                Description = p.Description,
                DepartmentId = p.DepartmentId,
                DepartmentName = p.Department != null ? p.Department.Name : null,
                Status = p.Status,
                Priority = p.Priority,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = p.Budget,
                ProgressPercentage = p.ProgressPercentage,
                TaskCount = p.Tasks.Count,
                CompletedTaskCount = p.Tasks.Count(t => t.Status == TaskItemStatus.Completed)
            })
            .ToListAsync();

        var managedProjectIds = managedProjects.Select(p => p.Id).ToList();

        var teamTasks = await _db.Tasks
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .Where(t => managedProjectIds.Contains(t.ProjectId) || (deptId.HasValue && t.Assignee!.DepartmentId == deptId.Value))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .Take(10)
            .Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                ProjectId = t.ProjectId,
                ProjectName = t.Project != null ? t.Project.Name : string.Empty,
                AssigneeId = t.AssigneeId,
                AssigneeName = t.Assignee != null ? $"{t.Assignee.FirstName} {t.Assignee.LastName}".Trim() : "Unassigned",
                AssigneeEmail = t.Assignee != null ? t.Assignee.Email : null,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours
            })
            .ToListAsync();

        var upcomingMeetings = await _db.Meetings
            .Include(m => m.Organizer)
            .Where(m => m.StartTime >= DateTime.UtcNow && m.Status == MeetingStatus.Scheduled)
            .Where(m => (managerEmpId.HasValue && m.OrganizerId == managerEmpId.Value) || m.Attendees.Any(a => managerEmpId.HasValue && a.EmployeeId == managerEmpId.Value))
            .OrderBy(m => m.StartTime)
            .Take(5)
            .Select(m => new MeetingDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                OrganizerId = m.OrganizerId,
                OrganizerName = m.Organizer != null ? $"{m.Organizer.FirstName} {m.Organizer.LastName}".Trim() : string.Empty,
                StartTime = m.StartTime,
                EndTime = m.EndTime,
                Location = m.Location,
                MeetingLink = m.MeetingLink,
                Status = m.Status
            })
            .ToListAsync();

        var dashboard = new ManagerDashboardDto
        {
            TeamSize = teamMembers.Count,
            ActiveProjects = managedProjects.Count(p => p.Status == ProjectStatus.Active),
            PendingTasks = teamTasks.Count(t => t.Status != TaskItemStatus.Completed),
            OverdueTasks = teamTasks.Count(t => t.IsOverdue),
            UpcomingMeetings = upcomingMeetings.Count,
            DepartmentName = deptName,
            TeamMembers = teamMembers,
            ManagedProjects = managedProjects,
            PriorityTeamTasks = teamTasks,
            UpcomingTeamMeetings = upcomingMeetings
        };

        return Ok(ApiResponse<ManagerDashboardDto>.Ok(dashboard));
    }

    [HttpGet("employee")]
    public async Task<ActionResult<ApiResponse<EmployeeDashboardDto>>> GetEmployeeDashboard()
    {
        var employeeId = _currentUser.EmployeeId;
        var userId = _currentUser.UserId;

        if (!employeeId.HasValue && userId.HasValue)
        {
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.UserId == userId.Value);
            employeeId = emp?.Id;
        }

        if (!employeeId.HasValue)
        {
            return Ok(ApiResponse<EmployeeDashboardDto>.Ok(new EmployeeDashboardDto()));
        }

        var myTasks = await _db.Tasks
            .Include(t => t.Project)
            .Where(t => t.AssigneeId == employeeId.Value)
            .OrderBy(t => t.Status == TaskItemStatus.Completed)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                ProjectId = t.ProjectId,
                ProjectName = t.Project != null ? t.Project.Name : string.Empty,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours,
                Notes = t.Notes
            })
            .ToListAsync();

        var myProjects = await _db.ProjectMembers
            .Include(pm => pm.Project)
                .ThenInclude(p => p!.Department)
            .Include(pm => pm.Project)
                .ThenInclude(p => p!.Manager)
            .Where(pm => pm.EmployeeId == employeeId.Value)
            .Select(pm => new ProjectDto
            {
                Id = pm.Project!.Id,
                Name = pm.Project.Name,
                Code = pm.Project.Code,
                Description = pm.Project.Description,
                DepartmentName = pm.Project.Department != null ? pm.Project.Department.Name : null,
                ManagerName = pm.Project.Manager != null ? $"{pm.Project.Manager.FirstName} {pm.Project.Manager.LastName}".Trim() : null,
                Status = pm.Project.Status,
                Priority = pm.Project.Priority,
                StartDate = pm.Project.StartDate,
                EndDate = pm.Project.EndDate,
                ProgressPercentage = pm.Project.ProgressPercentage
            })
            .ToListAsync();

        var myMeetings = await _db.Meetings
            .Include(m => m.Organizer)
            .Include(m => m.Attendees)
            .Where(m => m.Attendees.Any(a => a.EmployeeId == employeeId.Value) || m.OrganizerId == employeeId.Value)
            .Where(m => m.StartTime >= DateTime.UtcNow.AddHours(-2))
            .OrderBy(m => m.StartTime)
            .Take(5)
            .Select(m => new MeetingDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                OrganizerId = m.OrganizerId,
                OrganizerName = m.Organizer != null ? $"{m.Organizer.FirstName} {m.Organizer.LastName}".Trim() : string.Empty,
                StartTime = m.StartTime,
                EndTime = m.EndTime,
                Location = m.Location,
                MeetingLink = m.MeetingLink,
                Status = m.Status
            })
            .ToListAsync();

        var recentDocs = await _db.Documents
            .Include(d => d.Department)
            .Include(d => d.Project)
            .Where(d => d.IsPublic || d.UploadedById == employeeId.Value || (_currentUser.DepartmentId.HasValue && d.DepartmentId == _currentUser.DepartmentId.Value))
            .OrderByDescending(d => d.CreatedAt)
            .Take(5)
            .Select(d => new DocumentDto
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description,
                FileName = d.FileName,
                FilePath = d.FilePath,
                FileSizeBytes = d.FileSizeBytes,
                FileType = d.FileType,
                Category = d.Category,
                DepartmentName = d.Department != null ? d.Department.Name : null,
                ProjectName = d.Project != null ? d.Project.Name : null,
                CreatedAt = d.CreatedAt
            })
            .ToListAsync();

        var recentNotifications = userId.HasValue ? await _db.Notifications
            .Where(n => n.UserId == userId.Value)
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                LinkUrl = n.LinkUrl,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync() : new List<NotificationDto>();

        var dashboard = new EmployeeDashboardDto
        {
            ActiveProjectsCount = myProjects.Count(p => p.Status == ProjectStatus.Active),
            PendingTasksCount = myTasks.Count(t => t.Status != TaskItemStatus.Completed),
            OverdueTasksCount = myTasks.Count(t => t.IsOverdue),
            CompletedTasksCount = myTasks.Count(t => t.Status == TaskItemStatus.Completed),
            UpcomingMeetingsCount = myMeetings.Count,
            UnreadNotificationsCount = recentNotifications.Count(n => !n.IsRead),
            MyTasks = myTasks,
            MyProjects = myProjects,
            MyMeetings = myMeetings,
            RecentDocuments = recentDocs,
            RecentNotifications = recentNotifications
        };

        return Ok(ApiResponse<EmployeeDashboardDto>.Ok(dashboard));
    }

    private static string GetTimeAgo(DateTime dt)
    {
        var span = DateTime.UtcNow - dt;
        if (span.TotalMinutes < 1) return "Just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
        return $"{(int)span.TotalDays}d ago";
    }
}
