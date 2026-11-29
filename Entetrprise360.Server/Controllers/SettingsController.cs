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
public class SettingsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public SettingsController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpGet("system")]
    public async Task<ActionResult<ApiResponse<List<SystemSettingDto>>>> GetSystemSettings()
    {
        var query = _db.SystemSettings.AsQueryable();
        if (!_currentUser.IsAdmin)
        {
            // Non-admins only see non-sensitive general settings
            query = query.Where(s => s.Category == "General");
        }

        var settings = await query
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Key)
            .Select(s => new SystemSettingDto
            {
                Key = s.Key,
                Value = s.Value,
                Description = s.Description,
                Category = s.Category,
                UpdatedAt = s.UpdatedAt,
                UpdatedBy = s.UpdatedBy
            })
            .ToListAsync();

        return Ok(ApiResponse<List<SystemSettingDto>>.Ok(settings));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("system/{key}")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateSystemSetting(string key, [FromBody] UpdateSettingDto request)
    {
        var setting = await _db.SystemSettings.FindAsync(key);
        if (setting == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Setting key not found"));
        }

        setting.Value = request.Value;
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedBy = _currentUser.UserEmail ?? "Admin";

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_SETTING", "SystemSetting", key, $"Updated setting '{key}' to '{request.Value}'");

        return Ok(ApiResponse<bool>.Ok(true, "Setting updated successfully."));
    }
}
