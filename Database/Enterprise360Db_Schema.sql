-- ============================================================================
-- Enterprise360 - SQL Server Database Schema Script
-- Organization: BharatTech Enterprise Solutions Pvt. Ltd.
-- Target Engine: Microsoft SQL Server (2019 / 2022 / 2025 / LocalDB)
-- Note: Initial Identity Users & Seed Data are automatically populated on
--       first startup by Entetrprise360.Server/Infrastructure/Data/DataSeeder.cs
-- ============================================================================

IF DB_ID(N'Enterprise360Db') IS NULL
BEGIN
    CREATE DATABASE [Enterprise360Db];
END
GO

USE [Enterprise360Db];
GO

-- 1. Departments (ManagerId FK added after Employees table is created)
IF OBJECT_ID(N'[dbo].[Departments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Departments] (
        [Id]          INT             IDENTITY(1,1) NOT NULL,
        [Name]        NVARCHAR(MAX)   NOT NULL,
        [Code]        NVARCHAR(450)   NOT NULL,
        [Description] NVARCHAR(MAX)   NULL,
        [ManagerId]   INT             NULL,
        [Budget]      DECIMAL(18, 2)  NOT NULL,
        [Location]    NVARCHAR(MAX)   NULL,
        [CreatedAt]   DATETIME2       NOT NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_Departments_Code] ON [dbo].[Departments] ([Code]);
END
GO

-- 2. Users (Authentication & Role-Based Access)
IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]           INT            IDENTITY(1,1) NOT NULL,
        [Email]        NVARCHAR(450)  NOT NULL,
        [PasswordHash] NVARCHAR(MAX)  NOT NULL,
        [FirstName]    NVARCHAR(MAX)  NOT NULL,
        [LastName]     NVARCHAR(MAX)  NOT NULL,
        [Role]         NVARCHAR(MAX)  NOT NULL,
        [DepartmentId] INT            NULL,
        [Position]     NVARCHAR(MAX)  NULL,
        [IsActive]     BIT            NOT NULL,
        [CreatedAt]    DATETIME2      NOT NULL,
        [LastLoginAt]  DATETIME2      NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([Id]) ON DELETE SET NULL
    );
    CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
    CREATE INDEX [IX_Users_DepartmentId] ON [dbo].[Users] ([DepartmentId]);
END
GO

-- 3. RefreshTokens (JWT Refresh Token Rotation)
IF OBJECT_ID(N'[dbo].[RefreshTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[RefreshTokens] (
        [Id]              INT            IDENTITY(1,1) NOT NULL,
        [UserId]          INT            NOT NULL,
        [Token]           NVARCHAR(MAX)  NOT NULL,
        [Expires]         DATETIME2      NOT NULL,
        [Created]         DATETIME2      NOT NULL,
        [CreatedByIp]     NVARCHAR(MAX)  NULL,
        [Revoked]         DATETIME2      NULL,
        [RevokedByIp]     NVARCHAR(MAX)  NULL,
        [ReplacedByToken] NVARCHAR(MAX)  NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_RefreshTokens_UserId] ON [dbo].[RefreshTokens] ([UserId]);
END
GO

-- 4. Employees (HR Profiles)
IF OBJECT_ID(N'[dbo].[Employees]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [Id]           INT             IDENTITY(1,1) NOT NULL,
        [Code]         NVARCHAR(450)   NOT NULL,
        [UserId]       INT             NOT NULL,
        [FirstName]    NVARCHAR(MAX)   NOT NULL,
        [LastName]     NVARCHAR(MAX)   NOT NULL,
        [Email]        NVARCHAR(450)   NOT NULL,
        [Phone]        NVARCHAR(MAX)   NULL,
        [DepartmentId] INT             NULL,
        [Position]     NVARCHAR(MAX)   NOT NULL,
        [HireDate]     DATETIME2       NOT NULL,
        [Status]       INT             NOT NULL,
        [Salary]       DECIMAL(18, 2)  NOT NULL,
        [ManagerId]    INT             NULL,
        [AvatarUrl]    NVARCHAR(MAX)   NULL,
        [Location]     NVARCHAR(MAX)   NULL,
        [Skills]       NVARCHAR(MAX)   NULL,
        [Bio]          NVARCHAR(MAX)   NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Employees_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Employees_Employees_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Employees_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_Employees_Code] ON [dbo].[Employees] ([Code]);
    CREATE UNIQUE INDEX [IX_Employees_Email] ON [dbo].[Employees] ([Email]);
    CREATE UNIQUE INDEX [IX_Employees_UserId] ON [dbo].[Employees] ([UserId]);
    CREATE INDEX [IX_Employees_DepartmentId] ON [dbo].[Employees] ([DepartmentId]);
    CREATE INDEX [IX_Employees_ManagerId] ON [dbo].[Employees] ([ManagerId]);
END
GO

-- Deferred FK: Departments.ManagerId -> Employees.Id
IF OBJECT_ID(N'[dbo].[FK_Departments_Employees_ManagerId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Departments]
        ADD CONSTRAINT [FK_Departments_Employees_ManagerId]
        FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION;
    CREATE INDEX [IX_Departments_ManagerId] ON [dbo].[Departments] ([ManagerId]);
END
GO

-- 5. Projects
IF OBJECT_ID(N'[dbo].[Projects]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Projects] (
        [Id]                 INT             IDENTITY(1,1) NOT NULL,
        [Name]               NVARCHAR(MAX)   NOT NULL,
        [Code]               NVARCHAR(450)   NOT NULL,
        [Description]        NVARCHAR(MAX)   NULL,
        [DepartmentId]       INT             NULL,
        [ManagerId]          INT             NULL,
        [Status]             INT             NOT NULL,
        [Priority]           INT             NOT NULL,
        [StartDate]          DATETIME2       NOT NULL,
        [EndDate]            DATETIME2       NULL,
        [Budget]             DECIMAL(18, 2)  NOT NULL,
        [ProgressPercentage] INT             NOT NULL,
        [CreatedAt]          DATETIME2       NOT NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Projects_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Projects_Employees_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Projects_Code] ON [dbo].[Projects] ([Code]);
    CREATE INDEX [IX_Projects_DepartmentId] ON [dbo].[Projects] ([DepartmentId]);
    CREATE INDEX [IX_Projects_ManagerId] ON [dbo].[Projects] ([ManagerId]);
END
GO

-- 6. ProjectMembers (Many-to-Many Junction)
IF OBJECT_ID(N'[dbo].[ProjectMembers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProjectMembers] (
        [Id]            INT            IDENTITY(1,1) NOT NULL,
        [ProjectId]     INT            NOT NULL,
        [EmployeeId]    INT            NOT NULL,
        [RoleInProject] NVARCHAR(MAX)  NOT NULL,
        [JoinedDate]    DATETIME2      NOT NULL,
        CONSTRAINT [PK_ProjectMembers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProjectMembers_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ProjectMembers_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_ProjectMembers_ProjectId_EmployeeId] ON [dbo].[ProjectMembers] ([ProjectId], [EmployeeId]);
    CREATE INDEX [IX_ProjectMembers_EmployeeId] ON [dbo].[ProjectMembers] ([EmployeeId]);
END
GO

-- 7. Milestones (Project Milestones - FR-14)
IF OBJECT_ID(N'[dbo].[Milestones]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Milestones] (
        [Id]          INT            IDENTITY(1,1) NOT NULL,
        [ProjectId]   INT            NOT NULL,
        [Title]       NVARCHAR(MAX)  NOT NULL,
        [Description] NVARCHAR(MAX)  NULL,
        [DueDate]     DATETIME2      NOT NULL,
        [Status]      NVARCHAR(MAX)  NOT NULL,
        [CreatedAt]   DATETIME2      NOT NULL,
        CONSTRAINT [PK_Milestones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Milestones_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Milestones_ProjectId] ON [dbo].[Milestones] ([ProjectId]);
END
GO

-- 8. Tasks (Kanban Work Items - FR-16, FR-17, FR-18)
IF OBJECT_ID(N'[dbo].[Tasks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Tasks] (
        [Id]             INT            IDENTITY(1,1) NOT NULL,
        [Title]          NVARCHAR(MAX)  NOT NULL,
        [Description]    NVARCHAR(MAX)  NULL,
        [ProjectId]      INT            NOT NULL,
        [AssigneeId]     INT            NULL,
        [CreatorId]      INT            NULL,
        [Status]         INT            NOT NULL,
        [Priority]       INT            NOT NULL,
        [DueDate]        DATETIME2      NULL,
        [EstimatedHours] FLOAT          NOT NULL,
        [ActualHours]    FLOAT          NOT NULL,
        [CompletedAt]    DATETIME2      NULL,
        [CreatedAt]      DATETIME2      NOT NULL,
        [Notes]          NVARCHAR(MAX)  NULL,
        CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tasks_Employees_AssigneeId] FOREIGN KEY ([AssigneeId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tasks_Employees_CreatorId] FOREIGN KEY ([CreatorId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tasks_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Tasks_AssigneeId] ON [dbo].[Tasks] ([AssigneeId]);
    CREATE INDEX [IX_Tasks_CreatorId] ON [dbo].[Tasks] ([CreatorId]);
    CREATE INDEX [IX_Tasks_ProjectId] ON [dbo].[Tasks] ([ProjectId]);
END
GO

-- 9. TaskComments (Task Discussion Thread - FR-19)
IF OBJECT_ID(N'[dbo].[TaskComments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TaskComments] (
        [Id]          INT            IDENTITY(1,1) NOT NULL,
        [TaskId]      INT            NOT NULL,
        [AuthorId]    INT            NOT NULL,
        [CommentText] NVARCHAR(MAX)  NOT NULL,
        [CreatedAt]   DATETIME2      NOT NULL,
        CONSTRAINT [PK_TaskComments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TaskComments_Employees_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TaskComments_Tasks_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[Tasks] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_TaskComments_AuthorId] ON [dbo].[TaskComments] ([AuthorId]);
    CREATE INDEX [IX_TaskComments_TaskId] ON [dbo].[TaskComments] ([TaskId]);
END
GO

-- 10. Meetings
IF OBJECT_ID(N'[dbo].[Meetings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Meetings] (
        [Id]          INT            IDENTITY(1,1) NOT NULL,
        [Title]       NVARCHAR(MAX)  NOT NULL,
        [Description] NVARCHAR(MAX)  NULL,
        [OrganizerId] INT            NOT NULL,
        [StartTime]   DATETIME2      NOT NULL,
        [EndTime]     DATETIME2      NOT NULL,
        [Location]    NVARCHAR(MAX)  NULL,
        [MeetingLink] NVARCHAR(MAX)  NULL,
        [Status]      INT            NOT NULL,
        [CreatedAt]   DATETIME2      NOT NULL,
        CONSTRAINT [PK_Meetings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Meetings_Employees_OrganizerId] FOREIGN KEY ([OrganizerId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Meetings_OrganizerId] ON [dbo].[Meetings] ([OrganizerId]);
END
GO

-- 11. MeetingAttendees (Many-to-Many Junction)
IF OBJECT_ID(N'[dbo].[MeetingAttendees]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MeetingAttendees] (
        [Id]         INT IDENTITY(1,1) NOT NULL,
        [MeetingId]  INT NOT NULL,
        [EmployeeId] INT NOT NULL,
        [Status]     INT NOT NULL,
        CONSTRAINT [PK_MeetingAttendees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MeetingAttendees_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_MeetingAttendees_Meetings_MeetingId] FOREIGN KEY ([MeetingId]) REFERENCES [dbo].[Meetings] ([Id]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_MeetingAttendees_MeetingId_EmployeeId] ON [dbo].[MeetingAttendees] ([MeetingId], [EmployeeId]);
    CREATE INDEX [IX_MeetingAttendees_EmployeeId] ON [dbo].[MeetingAttendees] ([EmployeeId]);
END
GO

-- 12. Documents (Document Repository - FR-26, FR-28, FR-29)
IF OBJECT_ID(N'[dbo].[Documents]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Documents] (
        [Id]            INT            IDENTITY(1,1) NOT NULL,
        [Title]         NVARCHAR(MAX)  NOT NULL,
        [Description]   NVARCHAR(MAX)  NULL,
        [FileName]      NVARCHAR(MAX)  NOT NULL,
        [FilePath]      NVARCHAR(MAX)  NOT NULL,
        [FileSizeBytes] BIGINT         NOT NULL,
        [FileType]      NVARCHAR(MAX)  NOT NULL,
        [Category]      NVARCHAR(MAX)  NOT NULL,
        [DepartmentId]  INT            NULL,
        [ProjectId]     INT            NULL,
        [TaskId]        INT            NULL,
        [MeetingId]     INT            NULL,
        [UploadedById]  INT            NOT NULL,
        [IsPublic]      BIT            NOT NULL,
        [CreatedAt]     DATETIME2      NOT NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Documents_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Employees_UploadedById] FOREIGN KEY ([UploadedById]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Meetings_MeetingId] FOREIGN KEY ([MeetingId]) REFERENCES [dbo].[Meetings] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Tasks_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[Tasks] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Documents_DepartmentId] ON [dbo].[Documents] ([DepartmentId]);
    CREATE INDEX [IX_Documents_MeetingId] ON [dbo].[Documents] ([MeetingId]);
    CREATE INDEX [IX_Documents_ProjectId] ON [dbo].[Documents] ([ProjectId]);
    CREATE INDEX [IX_Documents_TaskId] ON [dbo].[Documents] ([TaskId]);
    CREATE INDEX [IX_Documents_UploadedById] ON [dbo].[Documents] ([UploadedById]);
END
GO

-- 13. DocumentVersions (Version History - FR-27)
IF OBJECT_ID(N'[dbo].[DocumentVersions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DocumentVersions] (
        [Id]            INT            IDENTITY(1,1) NOT NULL,
        [DocumentId]    INT            NOT NULL,
        [VersionNumber] INT            NOT NULL,
        [FileName]      NVARCHAR(MAX)  NOT NULL,
        [FilePath]      NVARCHAR(MAX)  NOT NULL,
        [FileSizeBytes] BIGINT         NOT NULL,
        [UploadedById]  INT            NOT NULL,
        [ChangeSummary] NVARCHAR(MAX)  NULL,
        [UploadedAt]    DATETIME2      NOT NULL,
        CONSTRAINT [PK_DocumentVersions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DocumentVersions_Documents_DocumentId] FOREIGN KEY ([DocumentId]) REFERENCES [dbo].[Documents] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DocumentVersions_Employees_UploadedById] FOREIGN KEY ([UploadedById]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_DocumentVersions_DocumentId] ON [dbo].[DocumentVersions] ([DocumentId]);
    CREATE INDEX [IX_DocumentVersions_UploadedById] ON [dbo].[DocumentVersions] ([UploadedById]);
END
GO

-- 14. Notifications
IF OBJECT_ID(N'[dbo].[Notifications]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Notifications] (
        [Id]        INT            IDENTITY(1,1) NOT NULL,
        [UserId]    INT            NOT NULL,
        [Title]     NVARCHAR(MAX)  NOT NULL,
        [Message]   NVARCHAR(MAX)  NOT NULL,
        [Type]      INT            NOT NULL,
        [LinkUrl]   NVARCHAR(MAX)  NULL,
        [IsRead]    BIT            NOT NULL,
        [CreatedAt] DATETIME2      NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Notifications_UserId] ON [dbo].[Notifications] ([UserId]);
END
GO

-- 15. AuditLogs
IF OBJECT_ID(N'[dbo].[AuditLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AuditLogs] (
        [Id]         INT            IDENTITY(1,1) NOT NULL,
        [UserId]     INT            NULL,
        [UserEmail]  NVARCHAR(MAX)  NOT NULL,
        [Action]     NVARCHAR(MAX)  NOT NULL,
        [EntityName] NVARCHAR(MAX)  NOT NULL,
        [EntityId]   NVARCHAR(MAX)  NULL,
        [Details]    NVARCHAR(MAX)  NULL,
        [IpAddress]  NVARCHAR(MAX)  NULL,
        [Timestamp]  DATETIME2      NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END
GO

-- 16. SystemSettings
IF OBJECT_ID(N'[dbo].[SystemSettings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SystemSettings] (
        [Key]         NVARCHAR(450)  NOT NULL,
        [Value]       NVARCHAR(MAX)  NOT NULL,
        [Description] NVARCHAR(MAX)  NOT NULL,
        [Category]    NVARCHAR(MAX)  NOT NULL,
        [UpdatedAt]   DATETIME2      NOT NULL,
        [UpdatedBy]   NVARCHAR(MAX)  NULL,
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Key])
    );
END
GO
