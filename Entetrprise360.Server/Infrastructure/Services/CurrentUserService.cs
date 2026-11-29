using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Domain.Enums;

namespace Entetrprise360.Server.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public int? UserId
    {
        get
        {
            var idClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                          ?? User?.FindFirst("userId")?.Value;
            return int.TryParse(idClaim, out var id) ? id : null;
        }
    }

    public string? UserEmail => User?.FindFirst(ClaimTypes.Email)?.Value;

    public string? Role => User?.FindFirst(ClaimTypes.Role)?.Value 
                           ?? User?.FindFirst("role")?.Value;

    public int? EmployeeId
    {
        get
        {
            var claim = User?.FindFirst("employeeId")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }

    public int? DepartmentId
    {
        get
        {
            var claim = User?.FindFirst("departmentId")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }

    public bool IsAdmin => string.Equals(Role, Roles.Admin, StringComparison.OrdinalIgnoreCase);

    public bool IsManager => string.Equals(Role, Roles.Manager, StringComparison.OrdinalIgnoreCase);

    public bool IsEmployee => string.Equals(Role, Roles.Employee, StringComparison.OrdinalIgnoreCase);
}
