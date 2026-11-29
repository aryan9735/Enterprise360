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

[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IAuditLogService _auditLog;
    private readonly ICurrentUserService _currentUser;

    public UsersController(
        ApplicationDbContext db,
        IPasswordHasher hasher,
        IAuditLogService auditLog,
        ICurrentUserService currentUser)
    {
        _db = db;
        _hasher = hasher;
        _auditLog = auditLog;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserListItemDto>>>> GetAll([FromQuery] string? search, [FromQuery] string? role, [FromQuery] bool? isActive)
    {
        var query = _db.Users
            .Include(u => u.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u => u.Email.ToLower().Contains(term) ||
                                     u.FirstName.ToLower().Contains(term) ||
                                     u.LastName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role == role);
        }

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        var users = await query
            .OrderBy(u => u.Email)
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role,
                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department != null ? u.Department.Name : null,
                Position = u.Position,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<UserListItemDto>>.Ok(users));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> GetById(int id)
    {
        var user = await _db.Users.Include(u => u.Department).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound(ApiResponse<UserListItemDto>.Fail("User not found"));
        }

        var dto = new UserListItemDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            Position = user.Position,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };

        return Ok(ApiResponse<UserListItemDto>.Ok(dto));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Create([FromBody] CreateUserDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<UserListItemDto>.Fail("Validation failed"));
        }

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == request.Email.Trim().ToLower()))
        {
            return BadRequest(ApiResponse<UserListItemDto>.Fail("A user with this email address already exists."));
        }

        var user = new User
        {
            Email = request.Email.Trim().ToLower(),
            PasswordHash = _hasher.HashPassword(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Role = request.Role,
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Create linked employee profile
        var employee = new Employee
        {
            Code = $"EMP-{(await _db.Employees.CountAsync() + 1):D4}",
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = request.Phone,
            DepartmentId = user.DepartmentId,
            Position = user.Position ?? "Team Member",
            Salary = request.Salary,
            ManagerId = request.ManagerId,
            Status = EmployeeStatus.Active,
            HireDate = DateTime.UtcNow
        };
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("CREATE_USER", "User", user.Id.ToString(), $"Created user account {user.Email} with role {user.Role}");

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ApiResponse<UserListItemDto>.Ok(new UserListItemDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            IsActive = user.IsActive
        }));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Update(int id, [FromBody] UpdateUserDto request)
    {
        var user = await _db.Users.Include(u => u.EmployeeProfile).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound(ApiResponse<UserListItemDto>.Fail("User not found"));
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Role = request.Role;
        user.DepartmentId = request.DepartmentId;
        user.Position = request.Position;
        user.IsActive = request.IsActive;

        if (user.EmployeeProfile != null)
        {
            user.EmployeeProfile.FirstName = user.FirstName;
            user.EmployeeProfile.LastName = user.LastName;
            user.EmployeeProfile.DepartmentId = user.DepartmentId;
            user.EmployeeProfile.Position = user.Position ?? user.EmployeeProfile.Position;
            user.EmployeeProfile.Status = user.IsActive ? EmployeeStatus.Active : EmployeeStatus.Inactive;
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_USER", "User", id.ToString(), $"Updated user {user.Email} (Role: {user.Role}, Active: {user.IsActive})");

        return Ok(ApiResponse<UserListItemDto>.Ok(new UserListItemDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            IsActive = user.IsActive
        }));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        if (id == _currentUser.UserId)
        {
            return BadRequest(ApiResponse<bool>.Fail("You cannot delete your own admin account."));
        }

        var user = await _db.Users.Include(u => u.EmployeeProfile).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound(ApiResponse<bool>.Fail("User not found"));
        }

        if (user.EmployeeProfile != null)
        {
            _db.Employees.Remove(user.EmployeeProfile);
        }
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_USER", "User", id.ToString(), $"Deleted user account {user.Email}");

        return Ok(ApiResponse<bool>.Ok(true, "User deleted successfully."));
    }
}
