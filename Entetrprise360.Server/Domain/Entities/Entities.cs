using System.Text.Json.Serialization;
using Entetrprise360.Server.Domain.Enums;

namespace Entetrprise360.Server.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Employee; // Admin, Manager, Employee
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public string? Position { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    [JsonIgnore]
    public List<RefreshToken> RefreshTokens { get; set; } = new();

    public Employee? EmployeeProfile { get; set; }
}

public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public string? CreatedByIp { get; set; }
    public DateTime? Revoked { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByToken { get; set; }
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsRevoked => Revoked != null;
    public bool IsActive => !IsRevoked && !IsExpired;
}

public class Employee
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int UserId { get; set; }
    public User? User { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Location { get; set; }
    public string? Skills { get; set; } // Comma separated or JSON
    public string? Bio { get; set; }

    public List<Employee> DirectReports { get; set; } = new();
    public List<ProjectMember> ProjectMemberships { get; set; } = new();
    public List<TaskItem> AssignedTasks { get; set; } = new();
    public List<MeetingAttendee> MeetingAttendees { get; set; } = new();
}

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public decimal Budget { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Employee> Employees { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
}

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public int ProgressPercentage { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ProjectMember> Members { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
    public List<Milestone> Milestones { get; set; } = new();
}

public class ProjectMember
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string RoleInProject { get; set; } = "Contributor"; // Lead, Contributor, Reviewer
    public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? AssigneeId { get; set; }
    public Employee? Assignee { get; set; }
    public int? CreatorId { get; set; }
    public Employee? Creator { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public double EstimatedHours { get; set; }
    public double ActualHours { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public List<TaskComment> Comments { get; set; } = new();
    public List<Document> Attachments { get; set; } = new();
}

public class Meeting
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrganizerId { get; set; }
    public Employee? Organizer { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<MeetingAttendee> Attendees { get; set; } = new();
}

public class MeetingAttendee
{
    public int Id { get; set; }
    public int MeetingId { get; set; }
    public Meeting? Meeting { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public AttendeeStatus Status { get; set; } = AttendeeStatus.Pending;
}

public class Document
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileType { get; set; } = string.Empty;
    public string Category { get; set; } = "General"; // Policy, Architecture, Roadmap, Report, General
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? TaskId { get; set; }
    public TaskItem? Task { get; set; }
    public int? MeetingId { get; set; }
    public Meeting? Meeting { get; set; }
    public int UploadedById { get; set; }
    public Employee? UploadedBy { get; set; }
    public bool IsPublic { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<DocumentVersion> Versions { get; set; } = new();
}

public class Milestone
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TaskComment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }
    public int AuthorId { get; set; }
    public Employee? Author { get; set; }
    public string CommentText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DocumentVersion
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public Document? Document { get; set; }
    public int VersionNumber { get; set; } = 1;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int UploadedById { get; set; }
    public Employee? UploadedBy { get; set; }
    public string? ChangeSummary { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // LOGIN, LOGOUT, CREATE_USER, UPDATE_ROLE, CREATE_PROJECT, etc.
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class SystemSetting
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "General"; // Security, General, Notification, Workflow
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
}
