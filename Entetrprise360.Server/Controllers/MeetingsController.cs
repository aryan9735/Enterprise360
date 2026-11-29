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
public class MeetingsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public MeetingsController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MeetingDto>>>> GetAll([FromQuery] string? search, [FromQuery] bool? upcomingOnly)
    {
        var query = _db.Meetings
            .Include(m => m.Organizer)
            .Include(m => m.Attendees)
                .ThenInclude(a => a.Employee)
            .AsQueryable();

        // Data scoping
        if (_currentUser.IsEmployee)
        {
            var empId = _currentUser.EmployeeId;
            if (empId.HasValue)
            {
                query = query.Where(m => m.OrganizerId == empId.Value || m.Attendees.Any(a => a.EmployeeId == empId.Value));
            }
            else
            {
                return Ok(ApiResponse<List<MeetingDto>>.Ok(new List<MeetingDto>()));
            }
        }
        else if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            if (mgrEmpId.HasValue)
            {
                query = query.Where(m => m.OrganizerId == mgrEmpId.Value ||
                                         m.Attendees.Any(a => a.EmployeeId == mgrEmpId.Value || (deptId.HasValue && a.Employee!.DepartmentId == deptId.Value)));
            }
        }

        if (upcomingOnly == true)
        {
            query = query.Where(m => m.EndTime >= DateTime.UtcNow && m.Status == MeetingStatus.Scheduled);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m => m.Title.ToLower().Contains(term) || (m.Description != null && m.Description.ToLower().Contains(term)));
        }

        var meetings = await query
            .OrderBy(m => m.StartTime)
            .Select(m => new MeetingDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                OrganizerId = m.OrganizerId,
                OrganizerName = m.Organizer != null ? $"{m.Organizer.FirstName} {m.Organizer.LastName}".Trim() : string.Empty,
                StartTime = m.StartTime,
                EndTime = m.EndTime,
                Location = m.Location,
                MeetingLink = m.MeetingLink,
                Status = m.Status,
                CreatedAt = m.CreatedAt,
                Attendees = m.Attendees.Select(a => new MeetingAttendeeDto
                {
                    Id = a.Id,
                    MeetingId = a.MeetingId,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee != null ? $"{a.Employee.FirstName} {a.Employee.LastName}".Trim() : string.Empty,
                    EmployeeEmail = a.Employee != null ? a.Employee.Email : string.Empty,
                    Status = a.Status
                }).ToList()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<MeetingDto>>.Ok(meetings));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<MeetingDto>>> GetById(int id)
    {
        var meeting = await _db.Meetings
            .Include(m => m.Organizer)
            .Include(m => m.Attendees)
                .ThenInclude(a => a.Employee)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (meeting == null)
        {
            return NotFound(ApiResponse<MeetingDto>.Fail("Meeting not found"));
        }

        var dto = new MeetingDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            Description = meeting.Description,
            OrganizerId = meeting.OrganizerId,
            OrganizerName = meeting.Organizer != null ? $"{meeting.Organizer.FirstName} {meeting.Organizer.LastName}".Trim() : string.Empty,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime,
            Location = meeting.Location,
            MeetingLink = meeting.MeetingLink,
            Status = meeting.Status,
            CreatedAt = meeting.CreatedAt,
            Attendees = meeting.Attendees.Select(a => new MeetingAttendeeDto
            {
                Id = a.Id,
                MeetingId = a.MeetingId,
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee != null ? $"{a.Employee.FirstName} {a.Employee.LastName}".Trim() : string.Empty,
                EmployeeEmail = a.Employee != null ? a.Employee.Email : string.Empty,
                Status = a.Status
            }).ToList()
        };

        return Ok(ApiResponse<MeetingDto>.Ok(dto));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<MeetingDto>>> Create([FromBody] CreateMeetingDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<MeetingDto>.Fail("Validation failed"));
        }

        var organizerId = _currentUser.EmployeeId ?? 1;

        var meeting = new Meeting
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            OrganizerId = organizerId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Location = request.Location,
            MeetingLink = request.MeetingLink,
            Status = MeetingStatus.Scheduled,
            CreatedAt = DateTime.UtcNow
        };

        _db.Meetings.Add(meeting);
        await _db.SaveChangesAsync();

        // Always add organizer as accepted attendee
        _db.MeetingAttendees.Add(new MeetingAttendee
        {
            MeetingId = meeting.Id,
            EmployeeId = organizerId,
            Status = AttendeeStatus.Accepted
        });

        if (request.AttendeeEmployeeIds != null)
        {
            foreach (var empId in request.AttendeeEmployeeIds.Where(id => id != organizerId).Distinct())
            {
                _db.MeetingAttendees.Add(new MeetingAttendee
                {
                    MeetingId = meeting.Id,
                    EmployeeId = empId,
                    Status = AttendeeStatus.Pending
                });

                // Notify attendee
                var user = await _db.Users.FirstOrDefaultAsync(u => u.EmployeeProfile != null && u.EmployeeProfile.Id == empId);
                if (user != null)
                {
                    _db.Notifications.Add(new Notification
                    {
                        UserId = user.Id,
                        Title = "New Meeting Invitation",
                        Message = $"You have been invited to '{meeting.Title}' on {meeting.StartTime:MMM dd, yyyy HH:mm}.",
                        Type = NotificationType.Info,
                        LinkUrl = "/employee/meetings",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("CREATE_MEETING", "Meeting", meeting.Id.ToString(), $"Scheduled meeting '{meeting.Title}'");

        return CreatedAtAction(nameof(GetById), new { id = meeting.Id }, ApiResponse<MeetingDto>.Ok(new MeetingDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime
        }));
    }

    [HttpPut("{id}/rsvp")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateRsvp(int id, [FromBody] AttendeeStatus status)
    {
        var empId = _currentUser.EmployeeId;
        if (!empId.HasValue)
        {
            return BadRequest(ApiResponse<bool>.Fail("Employee profile not associated"));
        }

        var attendee = await _db.MeetingAttendees.FirstOrDefaultAsync(a => a.MeetingId == id && a.EmployeeId == empId.Value);
        if (attendee == null)
        {
            return NotFound(ApiResponse<bool>.Fail("You are not listed as an attendee for this meeting."));
        }

        attendee.Status = status;
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<bool>.Ok(true, "RSVP updated"));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var meeting = await _db.Meetings.FindAsync(id);
        if (meeting == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Meeting not found"));
        }

        if (_currentUser.IsManager && meeting.OrganizerId != _currentUser.EmployeeId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<bool>.Fail("You can only delete meetings organized by you."));
        }

        _db.Meetings.Remove(meeting);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_MEETING", "Meeting", id.ToString(), $"Deleted meeting '{meeting.Title}'");

        return Ok(ApiResponse<bool>.Ok(true, "Meeting cancelled and deleted."));
    }
}
