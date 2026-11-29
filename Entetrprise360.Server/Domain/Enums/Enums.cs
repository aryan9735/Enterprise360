namespace Entetrprise360.Server.Domain.Enums;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Employee = "Employee";
}

public enum EmployeeStatus
{
    Active = 1,
    OnLeave = 2,
    Inactive = 3
}

public enum ProjectStatus
{
    Planning = 1,
    Active = 2,
    OnHold = 3,
    Completed = 4,
    Cancelled = 5
}

public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Urgent = 4
}

public enum TaskItemStatus
{
    ToDo = 1,
    InProgress = 2,
    InReview = 3,
    Completed = 4
}

public enum MeetingStatus
{
    Scheduled = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public enum AttendeeStatus
{
    Pending = 1,
    Accepted = 2,
    Declined = 3,
    Tentative = 4
}

public enum NotificationType
{
    Info = 1,
    Success = 2,
    Warning = 3,
    Alert = 4
}
