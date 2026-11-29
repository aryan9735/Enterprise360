using System.Security.Claims;
using Entetrprise360.Server.Domain.Entities;

namespace Entetrprise360.Server.Application.Common.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? UserEmail { get; }
    string? Role { get; }
    int? EmployeeId { get; }
    int? DepartmentId { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsManager { get; }
    bool IsEmployee { get; }
    ClaimsPrincipal? User { get; }
}

public interface ITokenService
{
    (string Token, DateTime Expires) GenerateJwtToken(User user, int? employeeId = null);
    RefreshToken GenerateRefreshToken(string ipAddress);
}

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public interface IAuditLogService
{
    Task LogAsync(string action, string entityName, string? entityId = null, string? details = null);
}
