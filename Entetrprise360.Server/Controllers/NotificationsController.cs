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
public class NotificationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public NotificationsController(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NotificationDto>>>> GetAll([FromQuery] bool? unreadOnly, [FromQuery] bool? all)
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            return Unauthorized(ApiResponse<List<NotificationDto>>.Fail("Unauthorized"));
        }

        var query = _db.Notifications
            .Include(n => n.User)
            .AsQueryable();

        if (all == true && _currentUser.Role == Roles.Admin)
        {
            // Administrator viewing full system broadcast and notification history
        }
        else
        {
            query = query.Where(n => n.UserId == userId.Value);
        }

        if (unreadOnly == true)
        {
            query = query.Where(n => !n.IsRead);
        }

        var notifications = await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                UserId = n.UserId,
                RecipientName = n.User != null ? (n.User.FirstName + " " + n.User.LastName) : null,
                RecipientRole = n.User != null ? n.User.Role : null,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                LinkUrl = n.LinkUrl,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<NotificationDto>>.Ok(notifications));
    }

    [HttpPut("{id}/read")]
    public async Task<ActionResult<ApiResponse<bool>>> MarkAsRead(int id)
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized"));
        }

        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId.Value);
        if (notification == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Notification not found"));
        }

        notification.IsRead = true;
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<bool>.Ok(true, "Notification marked as read"));
    }

    [HttpPut("read-all")]
    public async Task<ActionResult<ApiResponse<bool>>> MarkAllAsRead()
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized"));
        }

        var unread = await _db.Notifications.Where(n => n.UserId == userId.Value && !n.IsRead).ToListAsync();
        foreach (var n in unread)
        {
            n.IsRead = true;
        }

        await _db.SaveChangesAsync();
        return Ok(ApiResponse<bool>.Ok(true, "All notifications marked as read"));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("broadcast")]
    public async Task<ActionResult<ApiResponse<bool>>> Broadcast([FromBody] CreateNotificationDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<bool>.Fail("Validation failed"));
        }

        var usersQuery = _db.Users.Where(u => u.IsActive).AsQueryable();

        if (request.TargetUserId.HasValue)
        {
            usersQuery = usersQuery.Where(u => u.Id == request.TargetUserId.Value);
        }
        else if (!string.IsNullOrEmpty(request.TargetRole))
        {
            usersQuery = usersQuery.Where(u => u.Role == request.TargetRole);
        }
        else if (request.TargetDepartmentId.HasValue)
        {
            usersQuery = usersQuery.Where(u => u.DepartmentId == request.TargetDepartmentId.Value);
        }

        var users = await usersQuery.ToListAsync();

        foreach (var user in users)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Title = request.Title,
                Message = request.Message,
                Type = request.Type,
                LinkUrl = request.LinkUrl,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
        return Ok(ApiResponse<bool>.Ok(true, $"Notification sent to {users.Count} user(s)."));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var notification = await _db.Notifications.FindAsync(id);
        if (notification == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Notification not found"));
        }

        _db.Notifications.Remove(notification);
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<bool>.Ok(true, "Notification deleted successfully"));
    }
}
