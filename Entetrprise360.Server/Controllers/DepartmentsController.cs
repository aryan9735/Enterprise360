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
public class DepartmentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public DepartmentsController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DepartmentDto>>>> GetAll([FromQuery] string? search)
    {
        var query = _db.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .Include(d => d.Projects)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d => d.Name.ToLower().Contains(term) || d.Code.ToLower().Contains(term));
        }

        var departments = await query
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                Description = d.Description,
                ManagerId = d.ManagerId,
                ManagerName = d.Manager != null ? $"{d.Manager.FirstName} {d.Manager.LastName}".Trim() : null,
                Budget = _currentUser.IsAdmin ? d.Budget : 0, // Budget is privileged admin info
                Location = d.Location,
                CreatedAt = d.CreatedAt,
                EmployeeCount = d.Employees.Count,
                ProjectCount = d.Projects.Count
            })
            .ToListAsync();

        return Ok(ApiResponse<List<DepartmentDto>>.Ok(departments));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetById(int id)
    {
        var department = await _db.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .Include(d => d.Projects)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
        {
            return NotFound(ApiResponse<DepartmentDto>.Fail("Department not found"));
        }

        var dto = new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            Description = department.Description,
            ManagerId = department.ManagerId,
            ManagerName = department.Manager != null ? $"{department.Manager.FirstName} {department.Manager.LastName}".Trim() : null,
            Budget = _currentUser.IsAdmin ? department.Budget : 0,
            Location = department.Location,
            CreatedAt = department.CreatedAt,
            EmployeeCount = department.Employees.Count,
            ProjectCount = department.Projects.Count
        };

        return Ok(ApiResponse<DepartmentDto>.Ok(dto));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create([FromBody] CreateDepartmentDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<DepartmentDto>.Fail("Validation failed"));
        }

        if (await _db.Departments.AnyAsync(d => d.Code.ToLower() == request.Code.Trim().ToLower()))
        {
            return BadRequest(ApiResponse<DepartmentDto>.Fail("A department with this code already exists."));
        }

        var department = new Department
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim().ToUpper(),
            Description = request.Description,
            ManagerId = request.ManagerId,
            Budget = request.Budget,
            Location = request.Location,
            CreatedAt = DateTime.UtcNow
        };

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("CREATE_DEPARTMENT", "Department", department.Id.ToString(), $"Created department {department.Name}");

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, ApiResponse<DepartmentDto>.Ok(new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            Budget = department.Budget,
            Location = department.Location
        }));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Update(int id, [FromBody] UpdateDepartmentDto request)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound(ApiResponse<DepartmentDto>.Fail("Department not found"));
        }

        department.Name = request.Name.Trim();
        department.Code = request.Code.Trim().ToUpper();
        department.Description = request.Description;
        department.ManagerId = request.ManagerId;
        department.Budget = request.Budget;
        department.Location = request.Location;

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_DEPARTMENT", "Department", id.ToString(), $"Updated department {department.Name}");

        return Ok(ApiResponse<DepartmentDto>.Ok(new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            Budget = department.Budget,
            Location = department.Location
        }));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var department = await _db.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);
        if (department == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Department not found"));
        }

        if (department.Employees.Any())
        {
            return BadRequest(ApiResponse<bool>.Fail("Cannot delete department because employees are currently assigned to it."));
        }

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_DEPARTMENT", "Department", id.ToString(), $"Deleted department {department.Name}");

        return Ok(ApiResponse<bool>.Ok(true, "Department deleted successfully."));
    }
}
