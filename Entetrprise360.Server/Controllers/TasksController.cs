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
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;

    public TasksController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TaskItemDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? projectId,
        [FromQuery] int? assigneeId,
        [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskPriority? priority)
    {
        var query = _db.Tasks
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .Include(t => t.Creator)
            .AsQueryable();

        // Data Scoping
        if (_currentUser.IsEmployee)
        {
            var empId = _currentUser.EmployeeId;
            if (empId.HasValue)
            {
                query = query.Where(t => t.AssigneeId == empId.Value);
            }
            else
            {
                return Ok(ApiResponse<List<TaskItemDto>>.Ok(new List<TaskItemDto>()));
            }
        }
        else if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            query = query.Where(t => (t.Project != null && (t.Project.ManagerId == mgrEmpId || (deptId.HasValue && t.Project.DepartmentId == deptId.Value))) ||
                                     (t.Assignee != null && (t.Assignee.ManagerId == mgrEmpId || (deptId.HasValue && t.Assignee.DepartmentId == deptId.Value))));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(term) || (t.Description != null && t.Description.ToLower().Contains(term)));
        }

        if (projectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == projectId.Value);
        }

        if (assigneeId.HasValue && !_currentUser.IsEmployee)
        {
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        var tasks = await query
            .OrderBy(t => t.Status == TaskItemStatus.Completed)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                ProjectId = t.ProjectId,
                ProjectName = t.Project != null ? t.Project.Name : string.Empty,
                AssigneeId = t.AssigneeId,
                AssigneeName = t.Assignee != null ? $"{t.Assignee.FirstName} {t.Assignee.LastName}".Trim() : "Unassigned",
                AssigneeEmail = t.Assignee != null ? t.Assignee.Email : null,
                CreatorId = t.CreatorId,
                CreatorName = t.Creator != null ? $"{t.Creator.FirstName} {t.Creator.LastName}".Trim() : null,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours,
                CompletedAt = t.CompletedAt,
                CreatedAt = t.CreatedAt,
                Notes = t.Notes
            })
            .ToListAsync();

        return Ok(ApiResponse<List<TaskItemDto>>.Ok(tasks));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TaskItemDto>>> GetById(int id)
    {
        var task = await _db.Tasks
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .Include(t => t.Creator)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound(ApiResponse<TaskItemDto>.Fail("Task not found"));
        }

        // Authorization check (Prevent IDOR)
        if (_currentUser.IsEmployee && task.AssigneeId != _currentUser.EmployeeId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<TaskItemDto>.Fail("You are not authorized to view this task."));
        }

        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            var isAuthorized = (task.Project != null && (task.Project.ManagerId == mgrEmpId || (deptId.HasValue && task.Project.DepartmentId == deptId.Value))) ||
                               (task.Assignee != null && (task.Assignee.ManagerId == mgrEmpId || (deptId.HasValue && task.Assignee.DepartmentId == deptId.Value)));
            if (!isAuthorized)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<TaskItemDto>.Fail("You are not authorized to view this task."));
            }
        }

        var dto = new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            ProjectId = task.ProjectId,
            ProjectName = task.Project != null ? task.Project.Name : string.Empty,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee != null ? $"{task.Assignee.FirstName} {task.Assignee.LastName}".Trim() : "Unassigned",
            AssigneeEmail = task.Assignee != null ? task.Assignee.Email : null,
            CreatorId = task.CreatorId,
            CreatorName = task.Creator != null ? $"{task.Creator.FirstName} {task.Creator.LastName}".Trim() : null,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            CompletedAt = task.CompletedAt,
            CreatedAt = task.CreatedAt,
            Notes = task.Notes,
            CommentsCount = task.Comments.Count,
            Comments = task.Comments.OrderBy(c => c.CreatedAt).Select(c => new TaskCommentDto
            {
                Id = c.Id,
                TaskId = c.TaskId,
                AuthorId = c.AuthorId,
                AuthorName = c.Author != null ? $"{c.Author.FirstName} {c.Author.LastName}".Trim() : "Staff",
                AuthorEmail = c.Author != null ? c.Author.Email : null,
                AuthorAvatarUrl = c.Author != null ? c.Author.AvatarUrl : null,
                CommentText = c.CommentText,
                CreatedAt = c.CreatedAt
            }).ToList()
        };

        return Ok(ApiResponse<TaskItemDto>.Ok(dto));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskItemDto>>> Create([FromBody] CreateTaskItemDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<TaskItemDto>.Fail("Validation failed"));
        }

        var project = await _db.Projects.FindAsync(request.ProjectId);
        if (project == null)
        {
            return BadRequest(ApiResponse<TaskItemDto>.Fail("Specified project does not exist."));
        }

        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            if (project.ManagerId != mgrEmpId && project.DepartmentId != deptId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<TaskItemDto>.Fail("You cannot create tasks for projects outside your department."));
            }
        }

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            ProjectId = request.ProjectId,
            AssigneeId = request.AssigneeId,
            CreatorId = _currentUser.EmployeeId,
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        if (task.Status == TaskItemStatus.Completed)
        {
            task.CompletedAt = DateTime.UtcNow;
        }

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        // Create notification for assignee
        if (task.AssigneeId.HasValue)
        {
            var assigneeUser = await _db.Users.FirstOrDefaultAsync(u => u.EmployeeProfile != null && u.EmployeeProfile.Id == task.AssigneeId.Value);
            if (assigneeUser != null)
            {
                _db.Notifications.Add(new Notification
                {
                    UserId = assigneeUser.Id,
                    Title = "New Task Assigned",
                    Message = $"You have been assigned to '{task.Title}' in project '{project.Name}'.",
                    Type = NotificationType.Info,
                    LinkUrl = "/employee/tasks",
                    CreatedAt = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }
        }

        await _auditLog.LogAsync("CREATE_TASK", "Task", task.Id.ToString(), $"Created task '{task.Title}'");

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, ApiResponse<TaskItemDto>.Ok(new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            ProjectId = task.ProjectId,
            Status = task.Status,
            Priority = task.Priority
        }));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TaskItemDto>>> Update(int id, [FromBody] UpdateTaskItemDto request)
    {
        var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
        {
            return NotFound(ApiResponse<TaskItemDto>.Fail("Task not found"));
        }

        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            if (task.Project != null && task.Project.ManagerId != mgrEmpId && task.Project.DepartmentId != deptId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<TaskItemDto>.Fail("You cannot modify tasks outside your department."));
            }
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.AssigneeId = request.AssigneeId;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.EstimatedHours = request.EstimatedHours;
        task.ActualHours = request.ActualHours;
        task.Notes = request.Notes;

        if (task.Status != request.Status)
        {
            task.Status = request.Status;
            if (request.Status == TaskItemStatus.Completed)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_TASK", "Task", id.ToString(), $"Updated task '{task.Title}'");

        return Ok(ApiResponse<TaskItemDto>.Ok(new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Status = task.Status,
            Priority = task.Priority
        }));
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse<TaskItemDto>>> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto request)
    {
        var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
        {
            return NotFound(ApiResponse<TaskItemDto>.Fail("Task not found"));
        }

        if (_currentUser.IsEmployee && task.AssigneeId != _currentUser.EmployeeId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<TaskItemDto>.Fail("You can only update tasks assigned to you."));
        }

        task.Status = request.Status;
        if (request.ActualHours.HasValue)
        {
            task.ActualHours = request.ActualHours.Value;
        }
        if (!string.IsNullOrEmpty(request.Notes))
        {
            task.Notes = request.Notes;
        }
        if (request.Status == TaskItemStatus.Completed)
        {
            task.CompletedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        await _auditLog.LogAsync("UPDATE_TASK_STATUS", "Task", id.ToString(), $"Status updated to {request.Status}");

        return Ok(ApiResponse<TaskItemDto>.Ok(new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Status = task.Status,
            ActualHours = task.ActualHours,
            Notes = task.Notes
        }));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Task not found"));
        }

        if (_currentUser.IsManager)
        {
            var mgrEmpId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            if (task.Project != null && task.Project.ManagerId != mgrEmpId && task.Project.DepartmentId != deptId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<bool>.Fail("You cannot delete tasks outside your department."));
            }
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_TASK", "Task", id.ToString(), $"Deleted task '{task.Title}'");

        return Ok(ApiResponse<bool>.Ok(true, "Task deleted successfully."));
    }

    #region Task Comments (FR-19)
    [HttpGet("{id}/comments")]
    public async Task<ActionResult<ApiResponse<List<TaskCommentDto>>>> GetComments(int id)
    {
        var comments = await _db.TaskComments
            .Include(c => c.Author)
            .Where(c => c.TaskId == id)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new TaskCommentDto
            {
                Id = c.Id,
                TaskId = c.TaskId,
                AuthorId = c.AuthorId,
                AuthorName = c.Author != null ? $"{c.Author.FirstName} {c.Author.LastName}".Trim() : "Staff",
                AuthorEmail = c.Author != null ? c.Author.Email : null,
                AuthorAvatarUrl = c.Author != null ? c.Author.AvatarUrl : null,
                CommentText = c.CommentText,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<TaskCommentDto>>.Ok(comments));
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult<ApiResponse<TaskCommentDto>>> AddComment(int id, [FromBody] CreateTaskCommentDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CommentText))
        {
            return BadRequest(ApiResponse<TaskCommentDto>.Fail("Comment text cannot be empty"));
        }

        var task = await _db.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound(ApiResponse<TaskCommentDto>.Fail("Task not found"));
        }

        var authorId = _currentUser.EmployeeId ?? 1;

        var comment = new TaskComment
        {
            TaskId = id,
            AuthorId = authorId,
            CommentText = request.CommentText.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.TaskComments.Add(comment);
        await _db.SaveChangesAsync();

        var author = await _db.Employees.FindAsync(authorId);

        await _auditLog.LogAsync("COMMENT_TASK", "TaskComment", comment.Id.ToString(), $"Added comment to task '{task.Title}'");

        return Ok(ApiResponse<TaskCommentDto>.Ok(new TaskCommentDto
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            AuthorId = comment.AuthorId,
            AuthorName = author != null ? $"{author.FirstName} {author.LastName}".Trim() : "Staff",
            AuthorEmail = author?.Email,
            AuthorAvatarUrl = author?.AvatarUrl,
            CommentText = comment.CommentText,
            CreatedAt = comment.CreatedAt
        }));
    }
    #endregion
}
