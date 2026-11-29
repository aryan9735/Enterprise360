using Microsoft.AspNetCore.Http;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Domain.Entities;
using Entetrprise360.Server.Infrastructure.Data;

namespace Entetrprise360.Server.Infrastructure.Services;

public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUserService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(
        ApplicationDbContext db,
        ICurrentUserService currentUserService,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _currentUserService = currentUserService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(string action, string entityName, string? entityId = null, string? details = null)
    {
        try
        {
            var ip = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Local";
            var log = new AuditLog
            {
                UserId = _currentUserService.UserId,
                UserEmail = _currentUserService.UserEmail ?? "System",
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details,
                IpAddress = ip,
                Timestamp = DateTime.UtcNow
            };

            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }
        catch
        {
            // Logging failure should not disrupt main transaction flow
        }
    }
}
