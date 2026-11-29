using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Application.Common.Models;
using Entetrprise360.Server.Application.DTOs;
using Entetrprise360.Server.Domain.Entities;
using Entetrprise360.Server.Domain.Enums;
using Entetrprise360.Server.Infrastructure.Data;

namespace Entetrprise360.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public ProjectsController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetAll([FromQuery] string? search, [FromQuery] ProjectStatus? status, [FromQuery] int? departmentId)
    {
        var query = _db.Projects
            .Include(p => p.Department)
            .Include(p => p.Manager)
            .Include(p => p.Members)
                .ThenInclude(pm => pm.Employee)
            .Include(p => p.Tasks)
            .AsQueryable();

        // Data Scoping
        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            query = query.Where(p => (mgrEmpId.HasValue && p.ManagerId == mgrEmpId.Value) ||
                                     (deptId.HasValue && p.DepartmentId == deptId.Value) ||
                                     (mgrEmpId.HasValue && p.Members.Any(m => m.EmployeeId == mgrEmpId.Value)));
        }
        else if (_currentUser.IsEmployee)
        {
            var empId = _currentUser.EmployeeId;
            if (empId.HasValue)
            {
                query = query.Where(p => p.Members.Any(m => m.EmployeeId == empId.Value));
            }
            else
            {
                return Ok(ApiResponse<List<ProjectDto>>.Ok(new List<ProjectDto>()));
            }
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Code.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (departmentId.HasValue && _currentUser.IsAdmin)
        {
            query = query.Where(p => p.DepartmentId == departmentId.Value);
        }

        var projects = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                Description = p.Description,
                DepartmentId = p.DepartmentId,
                DepartmentName = p.Department != null ? p.Department.Name : null,
                ManagerId = p.ManagerId,
                ManagerName = p.Manager != null ? $"{p.Manager.FirstName} {p.Manager.LastName}".Trim() : null,
                Status = p.Status,
                Priority = p.Priority,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = _currentUser.IsAdmin || _currentUser.IsManager ? p.Budget : 0,
                ProgressPercentage = p.ProgressPercentage,
                CreatedAt = p.CreatedAt,
                MemberCount = p.Members.Count,
                TaskCount = p.Tasks.Count,
                CompletedTaskCount = p.Tasks.Count(t => t.Status == TaskItemStatus.Completed),
                Members = p.Members.Select(m => new ProjectMemberDto
                {
                    Id = m.Id,
                    ProjectId = m.ProjectId,
                    EmployeeId = m.EmployeeId,
                    EmployeeName = m.Employee != null ? $"{m.Employee.FirstName} {m.Employee.LastName}".Trim() : string.Empty,
                    EmployeeEmail = m.Employee != null ? m.Employee.Email : string.Empty,
                    Position = m.Employee != null ? m.Employee.Position : string.Empty,
                    RoleInProject = m.RoleInProject,
                    JoinedDate = m.JoinedDate
                }).ToList()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<ProjectDto>>.Ok(projects));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetById(int id)
    {
        var project = await _db.Projects
            .Include(p => p.Department)
            .Include(p => p.Manager)
            .Include(p => p.Members)
                .ThenInclude(pm => pm.Employee)
            .Include(p => p.Tasks)
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null)
        {
            return NotFound(ApiResponse<ProjectDto>.Fail("Project not found"));
        }

        // Authorization Scoping
        if (_currentUser.IsEmployee)
        {
            var empId = _currentUser.EmployeeId;
            if (!empId.HasValue || !project.Members.Any(m => m.EmployeeId == empId.Value))
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<ProjectDto>.Fail("You are not assigned to this project."));
            }
        }
        else if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            var authorized = (mgrEmpId.HasValue && project.ManagerId == mgrEmpId.Value) ||
                             (deptId.HasValue && project.DepartmentId == deptId.Value) ||
                             (mgrEmpId.HasValue && project.Members.Any(m => m.EmployeeId == mgrEmpId.Value));
            if (!authorized)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<ProjectDto>.Fail("Access denied to requested project."));
            }
        }

        var dto = new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Code = project.Code,
            Description = project.Description,
            DepartmentId = project.DepartmentId,
            DepartmentName = project.Department != null ? project.Department.Name : null,
            ManagerId = project.ManagerId,
            ManagerName = project.Manager != null ? $"{project.Manager.FirstName} {project.Manager.LastName}".Trim() : null,
            Status = project.Status,
            Priority = project.Priority,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Budget = _currentUser.IsAdmin || _currentUser.IsManager ? project.Budget : 0,
            ProgressPercentage = project.ProgressPercentage,
            CreatedAt = project.CreatedAt,
            MemberCount = project.Members.Count,
            TaskCount = project.Tasks.Count,
            CompletedTaskCount = project.Tasks.Count(t => t.Status == TaskItemStatus.Completed),
            Members = project.Members.Select(m => new ProjectMemberDto
            {
                Id = m.Id,
                ProjectId = m.ProjectId,
                EmployeeId = m.EmployeeId,
                EmployeeName = m.Employee != null ? $"{m.Employee.FirstName} {m.Employee.LastName}".Trim() : string.Empty,
                EmployeeEmail = m.Employee != null ? m.Employee.Email : string.Empty,
                Position = m.Employee != null ? m.Employee.Position : string.Empty,
                RoleInProject = m.RoleInProject,
                JoinedDate = m.JoinedDate
            }).ToList(),
            Milestones = project.Milestones.OrderBy(m => m.DueDate).Select(m => new MilestoneDto
            {
                Id = m.Id,
                ProjectId = m.ProjectId,
                Title = m.Title,
                Description = m.Description,
                DueDate = m.DueDate,
                Status = m.Status,
                CreatedAt = m.CreatedAt
            }).ToList()
        };

        return Ok(ApiResponse<ProjectDto>.Ok(dto));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Create([FromBody] CreateProjectDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<ProjectDto>.Fail("Validation failed"));
        }

        if (await _db.Projects.AnyAsync(p => p.Code.ToLower() == request.Code.Trim().ToLower()))
        {
            return BadRequest(ApiResponse<ProjectDto>.Fail("A project with this code already exists."));
        }

        var deptId = _currentUser.IsAdmin ? request.DepartmentId : _currentUser.DepartmentId;
        var managerId = _currentUser.IsAdmin ? request.ManagerId : _currentUser.EmployeeId;

        var project = new Project
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim().ToUpper(),
            Description = request.Description,
            DepartmentId = deptId,
            ManagerId = managerId,
            Status = request.Status,
            Priority = request.Priority,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Budget = request.Budget,
            ProgressPercentage = request.ProgressPercentage,
            CreatedAt = DateTime.UtcNow
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        if (request.MemberEmployeeIds != null && request.MemberEmployeeIds.Any())
        {
            foreach (var empId in request.MemberEmployeeIds.Distinct())
            {
                _db.ProjectMembers.Add(new ProjectMember
                {
                    ProjectId = project.Id,
                    EmployeeId = empId,
                    RoleInProject = "Contributor"
                });
            }
            await _db.SaveChangesAsync();
        }

        await _auditLog.LogAsync("CREATE_PROJECT", "Project", project.Id.ToString(), $"Created project {project.Name}");

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, ApiResponse<ProjectDto>.Ok(new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Code = project.Code,
            Status = project.Status
        }));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Update(int id, [FromBody] UpdateProjectDto request)
    {
        var project = await _db.Projects.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == id);
        if (project == null)
        {
            return NotFound(ApiResponse<ProjectDto>.Fail("Project not found"));
        }

        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            if (project.ManagerId != mgrEmpId && project.DepartmentId != deptId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<ProjectDto>.Fail("You cannot modify projects outside your department."));
            }
        }

        project.Name = request.Name.Trim();
        project.Code = request.Code.Trim().ToUpper();
        project.Description = request.Description;
        if (_currentUser.IsAdmin)
        {
            project.DepartmentId = request.DepartmentId;
            project.ManagerId = request.ManagerId;
            project.Budget = request.Budget;
        }
        project.Status = request.Status;
        project.Priority = request.Priority;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.ProgressPercentage = request.ProgressPercentage;

        if (request.MemberEmployeeIds != null)
        {
            var existingMemberIds = project.Members.Select(m => m.EmployeeId).ToList();
            var toRemove = project.Members.Where(m => !request.MemberEmployeeIds.Contains(m.EmployeeId)).ToList();
            var toAdd = request.MemberEmployeeIds.Where(empId => !existingMemberIds.Contains(empId)).ToList();

            _db.ProjectMembers.RemoveRange(toRemove);
            foreach (var empId in toAdd)
            {
                _db.ProjectMembers.Add(new ProjectMember
                {
                    ProjectId = project.Id,
                    EmployeeId = empId,
                    RoleInProject = "Contributor"
                });
            }
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_PROJECT", "Project", id.ToString(), $"Updated project {project.Name}");

        return Ok(ApiResponse<ProjectDto>.Ok(new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Code = project.Code,
            Status = project.Status,
            ProgressPercentage = project.ProgressPercentage
        }));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Project not found"));
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_PROJECT", "Project", id.ToString(), $"Deleted project {project.Name}");

        return Ok(ApiResponse<bool>.Ok(true, "Project deleted successfully."));
    }

    #region Project Milestones (FR-14)
    [HttpGet("{id}/milestones")]
    public async Task<ActionResult<ApiResponse<List<MilestoneDto>>>> GetMilestones(int id)
    {
        var milestones = await _db.Milestones
            .Where(m => m.ProjectId == id)
            .OrderBy(m => m.DueDate)
            .Select(m => new MilestoneDto
            {
                Id = m.Id,
                ProjectId = m.ProjectId,
                Title = m.Title,
                Description = m.Description,
                DueDate = m.DueDate,
                Status = m.Status,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<MilestoneDto>>.Ok(milestones));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPost("{id}/milestones")]
    public async Task<ActionResult<ApiResponse<MilestoneDto>>> CreateMilestone(int id, [FromBody] CreateMilestoneDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<MilestoneDto>.Fail("Validation failed"));
        }

        var project = await _db.Projects.FindAsync(id);
        if (project == null)
        {
            return NotFound(ApiResponse<MilestoneDto>.Fail("Project not found"));
        }

        var milestone = new Milestone
        {
            ProjectId = id,
            Title = request.Title.Trim(),
            Description = request.Description,
            DueDate = request.DueDate,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        _db.Milestones.Add(milestone);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("CREATE_MILESTONE", "Milestone", milestone.Id.ToString(), $"Created milestone '{milestone.Title}' for project {project.Name}");

        return Ok(ApiResponse<MilestoneDto>.Ok(new MilestoneDto
        {
            Id = milestone.Id,
            ProjectId = milestone.ProjectId,
            Title = milestone.Title,
            Description = milestone.Description,
            DueDate = milestone.DueDate,
            Status = milestone.Status,
            CreatedAt = milestone.CreatedAt
        }));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPut("{id}/milestones/{milestoneId}")]
    public async Task<ActionResult<ApiResponse<MilestoneDto>>> UpdateMilestone(int id, int milestoneId, [FromBody] UpdateMilestoneDto request)
    {
        var milestone = await _db.Milestones.FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == id);
        if (milestone == null)
        {
            return NotFound(ApiResponse<MilestoneDto>.Fail("Milestone not found"));
        }

        milestone.Title = request.Title.Trim();
        milestone.Description = request.Description;
        milestone.DueDate = request.DueDate;
        milestone.Status = request.Status;

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_MILESTONE", "Milestone", milestoneId.ToString(), $"Updated milestone '{milestone.Title}'");

        return Ok(ApiResponse<MilestoneDto>.Ok(new MilestoneDto
        {
            Id = milestone.Id,
            ProjectId = milestone.ProjectId,
            Title = milestone.Title,
            Description = milestone.Description,
            DueDate = milestone.DueDate,
            Status = milestone.Status,
            CreatedAt = milestone.CreatedAt
        }));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpDelete("{id}/milestones/{milestoneId}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMilestone(int id, int milestoneId)
    {
        var milestone = await _db.Milestones.FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == id);
        if (milestone == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Milestone not found"));
        }

        _db.Milestones.Remove(milestone);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_MILESTONE", "Milestone", milestoneId.ToString(), $"Deleted milestone '{milestone.Title}'");

        return Ok(ApiResponse<bool>.Ok(true, "Milestone removed successfully."));
    }
    #endregion
}
