using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Application.Common.Models;
using Entetrprise360.Server.Application.DTOs;
using Entetrprise360.Server.Domain.Entities;
using Entetrprise360.Server.Infrastructure.Data;

namespace Entetrprise360.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public AuthController(
        ApplicationDbContext db,
        IPasswordHasher hasher,
        ITokenService tokenService,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _hasher = hasher;
        _tokenService = tokenService;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Validation failed"));
        }

        var user = await _db.Users
            .Include(u => u.Department)
            .Include(u => u.EmployeeProfile)
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.Trim().ToLower());

        if (user == null || !_hasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            await _auditLog.LogAsync("LOGIN_FAILED", "User", null, $"Failed login attempt for {request.Email}");
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid email or password."));
        }

        if (!user.IsActive)
        {
            await _auditLog.LogAsync("LOGIN_BLOCKED", "User", user.Id.ToString(), $"Inactive user attempted login: {request.Email}");
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<AuthResponseDto>.Fail("Your account is deactivated. Contact an administrator."));
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Local";
        var refreshToken = _tokenService.GenerateRefreshToken(ip);
        user.RefreshTokens.Add(refreshToken);
        user.LastLoginAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        var (jwtToken, expires) = _tokenService.GenerateJwtToken(user, user.EmployeeProfile?.Id);

        await _auditLog.LogAsync("LOGIN_SUCCESS", "User", user.Id.ToString(), $"User logged in as {user.Role}");

        var userProfile = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            Position = user.Position,
            EmployeeId = user.EmployeeProfile?.Id,
            AvatarUrl = user.EmployeeProfile?.AvatarUrl
        };

        var response = new AuthResponseDto
        {
            AccessToken = jwtToken,
            RefreshToken = refreshToken.Token,
            ExpiresAt = expires,
            User = userProfile
        };

        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Login successful"));
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Refresh token is required."));
        }

        var user = await _db.Users
            .Include(u => u.Department)
            .Include(u => u.EmployeeProfile)
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == request.RefreshToken));

        if (user == null)
        {
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid refresh token."));
        }

        var existingToken = user.RefreshTokens.Single(x => x.Token == request.RefreshToken);

        if (existingToken.IsRevoked)
        {
            // Revoke all descendant tokens if a compromised token is reused
            foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
            {
                token.Revoked = DateTime.UtcNow;
                token.RevokedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            }
            await _db.SaveChangesAsync();
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Compromised token detected. Please log in again."));
        }

        if (existingToken.IsExpired)
        {
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Refresh token has expired. Please log in again."));
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Local";
        var newRefreshToken = _tokenService.GenerateRefreshToken(ip);
        existingToken.Revoked = DateTime.UtcNow;
        existingToken.RevokedByIp = ip;
        existingToken.ReplacedByToken = newRefreshToken.Token;

        user.RefreshTokens.Add(newRefreshToken);
        await _db.SaveChangesAsync();

        var (jwtToken, expires) = _tokenService.GenerateJwtToken(user, user.EmployeeProfile?.Id);

        var userProfile = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            Position = user.Position,
            EmployeeId = user.EmployeeProfile?.Id,
            AvatarUrl = user.EmployeeProfile?.AvatarUrl
        };

        var response = new AuthResponseDto
        {
            AccessToken = jwtToken,
            RefreshToken = newRefreshToken.Token,
            ExpiresAt = expires,
            User = userProfile
        };

        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Token refreshed successfully"));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<bool>>> Logout([FromBody] RefreshTokenRequestDto? request)
    {
        var userId = _currentUser.UserId;
        if (userId.HasValue)
        {
            var user = await _db.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == userId.Value);
            if (user != null)
            {
                if (!string.IsNullOrEmpty(request?.RefreshToken))
                {
                    var token = user.RefreshTokens.FirstOrDefault(t => t.Token == request.RefreshToken);
                    if (token != null)
                    {
                        token.Revoked = DateTime.UtcNow;
                        token.RevokedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();
                    }
                }
                else
                {
                    foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
                    {
                        token.Revoked = DateTime.UtcNow;
                    }
                }
                await _db.SaveChangesAsync();
            }

            await _auditLog.LogAsync("LOGOUT", "User", userId.Value.ToString(), "User logged out");
        }

        return Ok(ApiResponse<bool>.Ok(true, "Logged out successfully"));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetCurrentUser()
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            return Unauthorized(ApiResponse<UserProfileDto>.Fail("Unauthorized"));
        }

        var user = await _db.Users
            .Include(u => u.Department)
            .Include(u => u.EmployeeProfile)
            .FirstOrDefaultAsync(u => u.Id == userId.Value);

        if (user == null || !user.IsActive)
        {
            return Unauthorized(ApiResponse<UserProfileDto>.Fail("User not found or deactivated"));
        }

        var profile = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            Position = user.Position,
            EmployeeId = user.EmployeeProfile?.Id,
            AvatarUrl = user.EmployeeProfile?.AvatarUrl
        };

        return Ok(ApiResponse<UserProfileDto>.Ok(profile));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ChangePassword([FromBody] ChangePasswordDto request)
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized"));
        }

        var user = await _db.Users.FindAsync(userId.Value);
        if (user == null)
        {
            return NotFound(ApiResponse<bool>.Fail("User not found"));
        }

        if (!_hasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(ApiResponse<bool>.Fail("Current password is incorrect."));
        }

        user.PasswordHash = _hasher.HashPassword(request.NewPassword);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("PASSWORD_CHANGED", "User", user.Id.ToString(), "User changed password");

        return Ok(ApiResponse<bool>.Ok(true, "Password updated successfully."));
    }
}
