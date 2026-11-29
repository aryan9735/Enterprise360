using System.ComponentModel.DataAnnotations;
using Entetrprise360.Server.Domain.Enums;

namespace Entetrprise360.Server.Application.DTOs;

#region Auth DTOs
public class LoginRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserProfileDto User { get; set; } = null!;
}

public class ChangePasswordDto
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}

public class UserProfileDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? Position { get; set; }
    public int? EmployeeId { get; set; }
    public string? AvatarUrl { get; set; }
}
#endregion

#region User Management DTOs
public class UserListItemDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? Position { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CreateUserDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = Roles.Employee;

    public int? DepartmentId { get; set; }
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
}

public class UpdateUserDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = Roles.Employee;

    public int? DepartmentId { get; set; }
    public string? Position { get; set; }
    public bool IsActive { get; set; }
}
#endregion

#region Employee DTOs
public class EmployeeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public EmployeeStatus Status { get; set; }
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Location { get; set; }
    public string? Skills { get; set; }
    public string? Bio { get; set; }
    public int ActiveProjectsCount { get; set; }
    public int PendingTasksCount { get; set; }
}

public class CreateEmployeeDto
{
    public string? Code { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }

    [Required]
    public string Position { get; set; } = string.Empty;

    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
    public string? Location { get; set; }
    public string? Skills { get; set; }
    public string? Bio { get; set; }
}

public class UpdateEmployeeDto
{
    public string? Code { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }

    [Required]
    public string Position { get; set; } = string.Empty;

    public EmployeeStatus Status { get; set; }
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
    public string? Location { get; set; }
    public string? Skills { get; set; }
    public string? Bio { get; set; }
}
#endregion

#region Department DTOs
public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public decimal Budget { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; }
    public int EmployeeCount { get; set; }
    public int ProjectCount { get; set; }
}

public class CreateDepartmentDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;

    public string? Description { get; set; }
    public int? ManagerId { get; set; }
    public decimal Budget { get; set; }
    public string? Location { get; set; }
}

public class UpdateDepartmentDto : CreateDepartmentDto
{
}
#endregion

#region Project DTOs
public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public ProjectStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public int ProgressPercentage { get; set; }
    public DateTime CreatedAt { get; set; }
    public int MemberCount { get; set; }
    public int TaskCount { get; set; }
    public int CompletedTaskCount { get; set; }
    public List<ProjectMemberDto> Members { get; set; } = new();
    public List<MilestoneDto> Milestones { get; set; } = new();
}

public class MilestoneDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}

public class CreateMilestoneDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    [Required]
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Pending";
}

public class UpdateMilestoneDto : CreateMilestoneDto
{
}

public class ProjectMemberDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string RoleInProject { get; set; } = "Contributor";
    public DateTime JoinedDate { get; set; }
}

public class CreateProjectDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;

    public string? Description { get; set; }
    public int? DepartmentId { get; set; }
    public int? ManagerId { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public int ProgressPercentage { get; set; } = 0;
    public List<int>? MemberEmployeeIds { get; set; }
}

public class UpdateProjectDto : CreateProjectDto
{
}
#endregion

#region Task DTOs
public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public string? AssigneeEmail { get; set; }
    public int? CreatorId { get; set; }
    public string? CreatorName { get; set; }
    public TaskItemStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public double EstimatedHours { get; set; }
    public double ActualHours { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
    public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != TaskItemStatus.Completed;
    public int CommentsCount { get; set; }
    public List<TaskCommentDto> Comments { get; set; } = new();
}

public class TaskCommentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorEmail { get; set; }
    public string? AuthorAvatarUrl { get; set; }
    public string CommentText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateTaskCommentDto
{
    [Required]
    public string CommentText { get; set; } = string.Empty;
}

public class CreateTaskItemDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public int ProjectId { get; set; }

    public int? AssigneeId { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public double EstimatedHours { get; set; }
    public string? Notes { get; set; }
}

public class UpdateTaskItemDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public int? AssigneeId { get; set; }
    public TaskItemStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public double EstimatedHours { get; set; }
    public double ActualHours { get; set; }
    public string? Notes { get; set; }
}

public class UpdateTaskStatusDto
{
    [Required]
    public TaskItemStatus Status { get; set; }
    public double? ActualHours { get; set; }
    public string? Notes { get; set; }
}
#endregion

#region Meeting DTOs
public class MeetingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrganizerId { get; set; }
    public string OrganizerName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public MeetingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<MeetingAttendeeDto> Attendees { get; set; } = new();
}

public class MeetingAttendeeDto
{
    public int Id { get; set; }
    public int MeetingId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public AttendeeStatus Status { get; set; }
}

public class CreateMeetingDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public List<int>? AttendeeEmployeeIds { get; set; }
}
#endregion

#region Document DTOs
public class DocumentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileType { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public int? TaskId { get; set; }
    public string? TaskTitle { get; set; }
    public int? MeetingId { get; set; }
    public string? MeetingTitle { get; set; }
    public int UploadedById { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<DocumentVersionDto> Versions { get; set; } = new();
}

public class DocumentVersionDto
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public int VersionNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int UploadedById { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
    public string? ChangeSummary { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class CreateDocumentVersionDto
{
    public string? ChangeSummary { get; set; }
}

public class CreateDocumentDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public string FileName { get; set; } = string.Empty;

    public string FileType { get; set; } = "PDF";
    public long FileSizeBytes { get; set; } = 1024 * 500;
    public string Category { get; set; } = "General";
    public int? DepartmentId { get; set; }
    public int? ProjectId { get; set; }
    public bool IsPublic { get; set; }
}
#endregion

#region Notification DTOs
public class NotificationDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? RecipientName { get; set; }
    public string? RecipientRole { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateNotificationDto
{
    public int? TargetUserId { get; set; }
    public string? TargetRole { get; set; }
    public int? TargetDepartmentId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; } = NotificationType.Info;
    public string? LinkUrl { get; set; }
}
#endregion

#region AuditLog DTOs
public class AuditLogDto
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime Timestamp { get; set; }
}
#endregion

#region Dashboard DTOs
public class AdminDashboardDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int UpcomingMeetings { get; set; }
    public int TotalDocuments { get; set; }
    public List<RecentActivityItemDto> RecentActivities { get; set; } = new();
    public List<DepartmentWorkloadDto> DepartmentWorkloads { get; set; } = new();
    public List<ProjectStatusCountDto> ProjectStatusCounts { get; set; } = new();
}

public class ManagerDashboardDto
{
    public int TeamSize { get; set; }
    public int ActiveProjects { get; set; }
    public int PendingTasks { get; set; }
    public int OverdueTasks { get; set; }
    public int UpcomingMeetings { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public List<EmployeeDto> TeamMembers { get; set; } = new();
    public List<ProjectDto> ManagedProjects { get; set; } = new();
    public List<TaskItemDto> PriorityTeamTasks { get; set; } = new();
    public List<MeetingDto> UpcomingTeamMeetings { get; set; } = new();
}

public class EmployeeDashboardDto
{
    public int ActiveProjectsCount { get; set; }
    public int PendingTasksCount { get; set; }
    public int OverdueTasksCount { get; set; }
    public int CompletedTasksCount { get; set; }
    public int UpcomingMeetingsCount { get; set; }
    public int UnreadNotificationsCount { get; set; }
    public List<TaskItemDto> MyTasks { get; set; } = new();
    public List<ProjectDto> MyProjects { get; set; } = new();
    public List<MeetingDto> MyMeetings { get; set; } = new();
    public List<DocumentDto> RecentDocuments { get; set; } = new();
    public List<NotificationDto> RecentNotifications { get; set; } = new();
}

public class RecentActivityItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Type { get; set; } = "info";
}

public class DepartmentWorkloadDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public int ActiveProjectsCount { get; set; }
    public int PendingTasksCount { get; set; }
}

public class ProjectStatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}
#endregion

#region Setting DTOs
public class SystemSettingDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class UpdateSettingDto
{
    [Required]
    public string Value { get; set; } = string.Empty;
}
#endregion
