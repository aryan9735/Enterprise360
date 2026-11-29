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
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;
    private readonly IPasswordHasher _hasher;

    public EmployeesController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog,
        IPasswordHasher hasher)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
        _hasher = hasher;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<EmployeeDto>>>> GetAll([FromQuery] string? search, [FromQuery] int? departmentId, [FromQuery] EmployeeStatus? status)
    {
        var query = _db.Employees
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Include(e => e.ProjectMemberships)
                .ThenInclude(pm => pm.Project)
            .Include(e => e.AssignedTasks)
            .AsQueryable();

        // Server-side Role Scoping
        if (_currentUser.IsManager)
        {
            var deptId = _currentUser.DepartmentId;
            var managerEmpId = _currentUser.EmployeeId;
            if (deptId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == deptId.Value || e.ManagerId == managerEmpId);
            }
            else if (managerEmpId.HasValue)
            {
                query = query.Where(e => e.ManagerId == managerEmpId.Value);
            }
        }
        else if (_currentUser.IsEmployee)
        {
            // Employees only see colleagues in their projects or own profile
            var empId = _currentUser.EmployeeId;
            if (empId.HasValue)
            {
                var myProjectIds = await _db.ProjectMembers
                    .Where(pm => pm.EmployeeId == empId.Value)
                    .Select(pm => pm.ProjectId)
                    .ToListAsync();

                query = query.Where(e => e.Id == empId.Value || e.ProjectMemberships.Any(pm => myProjectIds.Contains(pm.ProjectId)));
            }
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e => e.Code.ToLower().Contains(term) ||
                                     e.FirstName.ToLower().Contains(term) ||
                                     e.LastName.ToLower().Contains(term) ||
                                     e.Email.ToLower().Contains(term) ||
                                     e.Position.ToLower().Contains(term));
        }

        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        var employees = await query
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Code = e.Code,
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
                Salary = _currentUser.IsAdmin ? e.Salary : 0, // Sensitive data hidden from non-admins
                ManagerId = e.ManagerId,
                ManagerName = e.Manager != null ? $"{e.Manager.FirstName} {e.Manager.LastName}".Trim() : null,
                AvatarUrl = e.AvatarUrl,
                Location = e.Location,
                Skills = e.Skills,
                Bio = e.Bio,
                ActiveProjectsCount = e.ProjectMemberships.Count(pm => pm.Project!.Status == ProjectStatus.Active),
                PendingTasksCount = e.AssignedTasks.Count(t => t.Status != TaskItemStatus.Completed)
            })
            .ToListAsync();

        return Ok(ApiResponse<List<EmployeeDto>>.Ok(employees));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(int id)
    {
        var employee = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Include(e => e.ProjectMemberships)
                .ThenInclude(pm => pm.Project)
            .Include(e => e.AssignedTasks)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            return NotFound(ApiResponse<EmployeeDto>.Fail("Employee not found"));
        }

        // Authorization validation (Prevent IDOR)
        if (_currentUser.IsEmployee && _currentUser.EmployeeId != id)
        {
            // Employee can only view colleagues in their shared project
            var myEmpId = _currentUser.EmployeeId;
            var sharesProject = false;
            if (myEmpId.HasValue)
            {
                var myProjectIds = await _db.ProjectMembers.Where(pm => pm.EmployeeId == myEmpId.Value).Select(pm => pm.ProjectId).ToListAsync();
                sharesProject = employee.ProjectMemberships.Any(pm => myProjectIds.Contains(pm.ProjectId));
            }

            if (!sharesProject)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<EmployeeDto>.Fail("Access denied to requested employee profile."));
            }
        }
        else if (_currentUser.IsManager)
        {
            var deptId = _currentUser.DepartmentId;
            var mgrEmpId = _currentUser.EmployeeId;
            if (deptId.HasValue && employee.DepartmentId != deptId.Value && employee.ManagerId != mgrEmpId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<EmployeeDto>.Fail("Access denied. Employee is not in your department/team."));
            }
        }

        var dto = new EmployeeDto
        {
            Id = employee.Id,
            Code = employee.Code,
            UserId = employee.UserId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department != null ? employee.Department.Name : null,
            Position = employee.Position,
            HireDate = employee.HireDate,
            Status = employee.Status,
            Salary = _currentUser.IsAdmin || _currentUser.EmployeeId == id ? employee.Salary : 0,
            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager != null ? $"{employee.Manager.FirstName} {employee.Manager.LastName}".Trim() : null,
            AvatarUrl = employee.AvatarUrl,
            Location = employee.Location,
            Skills = employee.Skills,
            Bio = employee.Bio,
            ActiveProjectsCount = employee.ProjectMemberships.Count(pm => pm.Project!.Status == ProjectStatus.Active),
            PendingTasksCount = employee.AssignedTasks.Count(t => t.Status != TaskItemStatus.Completed)
        };

        return Ok(ApiResponse<EmployeeDto>.Ok(dto));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create([FromBody] CreateEmployeeDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<EmployeeDto>.Fail("Validation failed"));
        }

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == request.Email.Trim().ToLower()))
        {
            return BadRequest(ApiResponse<EmployeeDto>.Fail("A user with this email address already exists."));
        }

        // Create User account for employee
        var user = new User
        {
            Email = request.Email.Trim().ToLower(),
            PasswordHash = _hasher.HashPassword("Welcome@123456"),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Role = Roles.Employee,
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            IsActive = true
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var empCode = !string.IsNullOrWhiteSpace(request.Code) 
            ? request.Code.Trim().ToUpper() 
            : $"EMP-{(await _db.Employees.CountAsync() + 1):D4}";

        var employee = new Employee
        {
            Code = empCode,
            UserId = user.Id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim().ToLower(),
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            HireDate = request.HireDate,
            Status = request.Status,
            Salary = request.Salary,
            ManagerId = request.ManagerId,
            Location = request.Location,
            Skills = request.Skills,
            Bio = request.Bio
        };
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("CREATE_EMPLOYEE", "Employee", employee.Id.ToString(), $"Created employee {employee.FirstName} {employee.LastName}");

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, ApiResponse<EmployeeDto>.Ok(new EmployeeDto
        {
            Id = employee.Id,
            UserId = employee.UserId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Position = employee.Position,
            DepartmentId = employee.DepartmentId,
            Status = employee.Status
        }));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(int id, [FromBody] UpdateEmployeeDto request)
    {
        var employee = await _db.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound(ApiResponse<EmployeeDto>.Fail("Employee not found"));
        }

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            employee.Code = request.Code.Trim().ToUpper();
        }
        employee.Phone = request.Phone;
        employee.DepartmentId = request.DepartmentId;
        employee.Position = request.Position;
        employee.Status = request.Status;
        employee.Salary = request.Salary;
        employee.ManagerId = request.ManagerId;
        employee.Location = request.Location;
        employee.Skills = request.Skills;
        employee.Bio = request.Bio;

        if (employee.User != null)
        {
            employee.User.FirstName = request.FirstName.Trim();
            employee.User.LastName = request.LastName.Trim();
            employee.User.DepartmentId = request.DepartmentId;
            employee.User.Position = request.Position;
            employee.User.IsActive = request.Status != EmployeeStatus.Inactive;
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_EMPLOYEE", "Employee", id.ToString(), $"Updated employee {employee.FirstName} {employee.LastName}");

        return Ok(ApiResponse<EmployeeDto>.Ok(new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Position = employee.Position,
            DepartmentId = employee.DepartmentId,
            Status = employee.Status
        }));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var employee = await _db.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Employee not found"));
        }

        if (employee.UserId == _currentUser.UserId)
        {
            return BadRequest(ApiResponse<bool>.Fail("You cannot delete your own account."));
        }

        _db.Employees.Remove(employee);
        if (employee.User != null)
        {
            _db.Users.Remove(employee.User);
        }
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_EMPLOYEE", "Employee", id.ToString(), $"Deleted employee {employee.FirstName} {employee.LastName}");

        return Ok(ApiResponse<bool>.Ok(true, "Employee deleted successfully."));
    }
}
