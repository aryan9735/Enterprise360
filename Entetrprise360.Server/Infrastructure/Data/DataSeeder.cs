using Microsoft.EntityFrameworkCore;
using Entetrprise360.Server.Application.Common.Interfaces;
using Entetrprise360.Server.Domain.Entities;
using Entetrprise360.Server.Domain.Enums;

namespace Entetrprise360.Server.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IPasswordHasher hasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync())
        {
            return; // Already seeded
        }

        // 1. Departments (BharatTech Enterprise Solutions Pvt. Ltd.)
        var deptEng = new Department
        {
            Name = "Engineering & Cloud",
            Code = "ENG",
            Description = "Core software engineering, microservices, and cloud infrastructure.",
            Budget = 18000000m,
            Location = "Bengaluru - Outer Ring Road Tech Park",
            CreatedAt = DateTime.UtcNow.AddMonths(-8)
        };

        var deptPrd = new Department
        {
            Name = "Product & UX Design",
            Code = "PRD",
            Description = "Product strategy, user research, and enterprise design systems.",
            Budget = 8500000m,
            Location = "Pune - Hinjewadi Phase 2",
            CreatedAt = DateTime.UtcNow.AddMonths(-8)
        };

        var deptMkt = new Department
        {
            Name = "Marketing & Growth",
            Code = "MKT",
            Description = "Pan-India brand strategy, B2B growth, and digital campaigns.",
            Budget = 6500000m,
            Location = "Mumbai - Bandra Kurla Complex (BKC)",
            CreatedAt = DateTime.UtcNow.AddMonths(-7)
        };

        var deptOps = new Department
        {
            Name = "Enterprise IT Operations",
            Code = "OPS",
            Description = "IT governance, cybersecurity, ISO/DPDP compliance, and infra ops.",
            Budget = 9500000m,
            Location = "Hyderabad - HITEC City",
            CreatedAt = DateTime.UtcNow.AddMonths(-7)
        };

        var deptHR = new Department
        {
            Name = "Human Resources",
            Code = "HR",
            Description = "Talent acquisition, people operations, L&D, and employee engagement.",
            Budget = 4800000m,
            Location = "Ahmedabad - GIFT City",
            CreatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        var deptFin = new Department
        {
            Name = "Finance & Compliance",
            Code = "FIN",
            Description = "Corporate finance, GST/tax compliance, payroll, and budgeting.",
            Budget = 5500000m,
            Location = "Gurugram - DLF Cyber City",
            CreatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        db.Departments.AddRange(deptEng, deptPrd, deptMkt, deptOps, deptHR, deptFin);
        await db.SaveChangesAsync();

        // 2. Identity Users & Linked Employee Profiles
        var adminUser = CreateUser("admin@bharattech.in", "Admin@123456", "Aryan", "Patel", Roles.Admin, deptOps.Id, "Chief Enterprise Administrator", hasher, -8);
        var mgrEngUser = CreateUser("rohan.deshmukh@bharattech.in", "Manager@123456", "Rohan", "Deshmukh", Roles.Manager, deptEng.Id, "Director of Engineering", hasher, -7);
        var mgrMktUser = CreateUser("sneha.iyer@bharattech.in", "Manager@123456", "Sneha", "Iyer", Roles.Manager, deptMkt.Id, "Head of Growth & Marketing", hasher, -7);
        var mgrPrdUser = CreateUser("vikram.mehta@bharattech.in", "Manager@123456", "Vikram", "Mehta", Roles.Manager, deptPrd.Id, "VP of Product & Design", hasher, -6);
        var mgrOpsUser = CreateUser("kavita.kulkarni@bharattech.in", "Manager@123456", "Kavita", "Kulkarni", Roles.Manager, deptOps.Id, "IT Operations & Security Lead", hasher, -6);

        var emp1User = CreateUser("priya.sharma@bharattech.in", "Employee@123456", "Priya", "Sharma", Roles.Employee, deptEng.Id, "Senior Full-Stack Engineer", hasher, -6);
        var emp2User = CreateUser("karthik.reddy@bharattech.in", "Employee@123456", "Karthik", "Reddy", Roles.Employee, deptEng.Id, "Cloud & DevOps Engineer", hasher, -5);
        var emp3User = CreateUser("siddharth.joshi@bharattech.in", "Employee@123456", "Siddharth", "Joshi", Roles.Employee, deptEng.Id, "Backend .NET Architect", hasher, -5);
        var emp4User = CreateUser("ananya.nair@bharattech.in", "Employee@123456", "Ananya", "Nair", Roles.Employee, deptPrd.Id, "Senior UI/UX Designer", hasher, -5);
        var emp5User = CreateUser("neha.verma@bharattech.in", "Employee@123456", "Neha", "Verma", Roles.Employee, deptMkt.Id, "Digital Campaign Specialist", hasher, -4);
        var emp6User = CreateUser("rahul.gupta@bharattech.in", "Employee@123456", "Rahul", "Gupta", Roles.Employee, deptHR.Id, "Talent Acquisition Partner", hasher, -4);
        var emp7User = CreateUser("meera.krishnan@bharattech.in", "Employee@123456", "Meera", "Krishnan", Roles.Employee, deptFin.Id, "Senior Financial Analyst", hasher, -4);
        var emp8User = CreateUser("ayush.trivedi@bharattech.in", "Employee@123456", "Ayush", "Trivedi", Roles.Employee, deptEng.Id, "QA Automation Engineer", hasher, -3);
        var emp9User = CreateUser("devendra.chauhan@bharattech.in", "Employee@123456", "Devendra", "Chauhan", Roles.Employee, deptOps.Id, "Security Compliance Analyst", hasher, -3);

        db.Users.AddRange(
            adminUser, mgrEngUser, mgrMktUser, mgrPrdUser, mgrOpsUser,
            emp1User, emp2User, emp3User, emp4User, emp5User, emp6User, emp7User, emp8User, emp9User
        );
        await db.SaveChangesAsync();

        var adminEmp = CreateEmp("EMP-0001", adminUser, "+91 98250 10001", 3200000m, null, "Ahmedabad - GIFT City", "Enterprise Architecture, Security Governance, Cloud DevOps", "Overseeing BharatTech platform security, access policies, and enterprise governance.", -36);
        db.Employees.Add(adminEmp);
        await db.SaveChangesAsync();

        var mgrEngEmp = CreateEmp("EMP-0002", mgrEngUser, "+91 98450 20002", 2850000m, adminEmp.Id, "Bengaluru - ORR Tech Park", ".NET 8, Angular, Microservices, System Design, Agile", "Leading core cloud engineering and distributed systems delivery across India.", -30);
        var mgrMktEmp = CreateEmp("EMP-0003", mgrMktUser, "+91 98200 30003", 2200000m, adminEmp.Id, "Mumbai - BKC", "B2B Growth, Brand Strategy, Enterprise Marketing, Analytics", "Driving BharatTech's pan-India enterprise brand positioning and demand generation.", -28);
        var mgrPrdEmp = CreateEmp("EMP-0004", mgrPrdUser, "+91 98220 40004", 2400000m, adminEmp.Id, "Pune - Hinjewadi", "Product Management, Design Systems, UX Research, Roadmapping", "Shaping product vision and intuitive enterprise user experiences.", -26);
        var mgrOpsEmp = CreateEmp("EMP-0005", mgrOpsUser, "+91 98490 50005", 2150000m, adminEmp.Id, "Hyderabad - HITEC City", "ITIL, ISO 27001, DPDP Compliance, Azure Security", "Managing infrastructure reliability, audits, and compliance.", -24);

        db.Employees.AddRange(mgrEngEmp, mgrMktEmp, mgrPrdEmp, mgrOpsEmp);
        await db.SaveChangesAsync();

        deptEng.ManagerId = mgrEngEmp.Id;
        deptMkt.ManagerId = mgrMktEmp.Id;
        deptPrd.ManagerId = mgrPrdEmp.Id;
        deptOps.ManagerId = mgrOpsEmp.Id;

        var emp1 = CreateEmp("EMP-0006", emp1User, "+91 98801 60006", 1650000m, mgrEngEmp.Id, "Bengaluru - ORR Tech Park", "Angular 17, TypeScript, C#, SQL Server, REST APIs", "Full-stack engineer building modular enterprise portals and Kanban workflows.", -18);
        var emp2 = CreateEmp("EMP-0007", emp2User, "+91 98480 60007", 1580000m, mgrEngEmp.Id, "Hyderabad - HITEC City", "Kubernetes, Docker, Azure DevOps, Terraform, CI/CD", "Cloud engineer automating multi-region deployments and observability.", -16);
        var emp3 = CreateEmp("EMP-0008", emp3User, "+91 98451 60008", 1850000m, mgrEngEmp.Id, "Bengaluru - ORR Tech Park", ".NET 8, Entity Framework Core, SQL Server, Redis, gRPC", "Backend architect focused on high-throughput APIs and database optimization.", -20);
        var emp4 = CreateEmp("EMP-0009", emp4User, "+91 98230 60009", 1420000m, mgrPrdEmp.Id, "Pune - Hinjewadi", "Figma, Design Systems, WCAG Accessibility, Prototyping", "Crafting responsive interfaces and unified design tokens.", -14);
        var emp5 = CreateEmp("EMP-0010", emp5User, "+91 98201 60010", 1150000m, mgrMktEmp.Id, "Mumbai - BKC", "SEO, LinkedIn Ads, Content Strategy, HubSpot Analytics", "Managing digital campaigns and enterprise lead funnels.", -12);
        var emp6 = CreateEmp("EMP-0011", emp6User, "+91 98251 60011", 1050000m, adminEmp.Id, "Ahmedabad - GIFT City", "Technical Recruiting, Onboarding, HR Policies, Workday", "Scaling engineering and product teams across Indian tech hubs.", -15);
        var emp7 = CreateEmp("EMP-0012", emp7User, "+91 98110 60012", 1320000m, adminEmp.Id, "Gurugram - Cyber City", "Financial Modeling, GST Compliance, Budgeting, PowerBI", "Managing departmental budgets, vendor payouts, and financial reporting.", -14);
        var emp8 = CreateEmp("EMP-0013", emp8User, "+91 98221 60013", 1200000m, mgrEngEmp.Id, "Pune - Hinjewadi", "Playwright, Selenium, xUnit, API Testing, Performance QA", "Ensuring zero-defect releases across web portals and APIs.", -10);
        var emp9 = CreateEmp("EMP-0014", emp9User, "+91 98112 60014", 1280000m, mgrOpsEmp.Id, "Gurugram - Cyber City", "SIEM, Vulnerability Assessment, SOC 2, IAM", "Hardening enterprise identity controls and audit trails.", -11);

        db.Employees.AddRange(emp1, emp2, emp3, emp4, emp5, emp6, emp7, emp8, emp9);
        await db.SaveChangesAsync();

        // 3. Projects
        var projUpi = new Project
        {
            Name = "UPI & Core Banking Cloud Migration",
            Code = "PRJ-ENG-01",
            Description = "Migrate legacy on-prem payment settlement services to .NET 8 microservices on Azure India Central.",
            DepartmentId = deptEng.Id,
            ManagerId = mgrEngEmp.Id,
            Status = ProjectStatus.Active,
            Priority = TaskPriority.Urgent,
            StartDate = DateTime.UtcNow.AddMonths(-3),
            EndDate = DateTime.UtcNow.AddMonths(3),
            Budget = 6500000m,
            ProgressPercentage = 68,
            CreatedAt = DateTime.UtcNow.AddMonths(-3)
        };

        var projSuperApp = new Project
        {
            Name = "BharatTech Unified Employee SuperApp",
            Code = "PRJ-ENG-02",
            Description = "Centralized HR, Kanban tasks, meetings, and document vault portal for pan-India staff.",
            DepartmentId = deptEng.Id,
            ManagerId = mgrEngEmp.Id,
            Status = ProjectStatus.Active,
            Priority = TaskPriority.High,
            StartDate = DateTime.UtcNow.AddMonths(-2),
            EndDate = DateTime.UtcNow.AddMonths(4),
            Budget = 4200000m,
            ProgressPercentage = 52,
            CreatedAt = DateTime.UtcNow.AddMonths(-2)
        };

        var projBrand = new Project
        {
            Name = "Pan-India Enterprise Brand Refresh",
            Code = "PRJ-MKT-01",
            Description = "Launch refreshed corporate identity across Bengaluru, Mumbai, Pune, and Delhi NCR.",
            DepartmentId = deptMkt.Id,
            ManagerId = mgrMktEmp.Id,
            Status = ProjectStatus.Active,
            Priority = TaskPriority.Medium,
            StartDate = DateTime.UtcNow.AddMonths(-2),
            EndDate = DateTime.UtcNow.AddMonths(1),
            Budget = 2800000m,
            ProgressPercentage = 80,
            CreatedAt = DateTime.UtcNow.AddMonths(-2)
        };

        var projDesign = new Project
        {
            Name = "Next-Gen Design System & Accessibility",
            Code = "PRJ-PRD-01",
            Description = "Standardize WCAG 2.1 AA compliant Angular components and Chart.js visual guidelines.",
            DepartmentId = deptPrd.Id,
            ManagerId = mgrPrdEmp.Id,
            Status = ProjectStatus.Active,
            Priority = TaskPriority.High,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            EndDate = DateTime.UtcNow.AddMonths(2),
            Budget = 1950000m,
            ProgressPercentage = 55,
            CreatedAt = DateTime.UtcNow.AddMonths(-1)
        };

        var projCompliance = new Project
        {
            Name = "ISO 27001 & DPDP Act Compliance Audit",
            Code = "PRJ-OPS-01",
            Description = "Implement India Digital Personal Data Protection (DPDP) Act controls and audit logging.",
            DepartmentId = deptOps.Id,
            ManagerId = mgrOpsEmp.Id,
            Status = ProjectStatus.Planning,
            Priority = TaskPriority.High,
            StartDate = DateTime.UtcNow.AddDays(-10),
            EndDate = DateTime.UtcNow.AddMonths(5),
            Budget = 3100000m,
            ProgressPercentage = 25,
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };

        var projPayroll = new Project
        {
            Name = "Automated Payroll & TDS Engine v3",
            Code = "PRJ-FIN-01",
            Description = "Automated Form-16, PF, and TDS reconciliation integrated with Finance portal.",
            DepartmentId = deptFin.Id,
            ManagerId = adminEmp.Id,
            Status = ProjectStatus.Completed,
            Priority = TaskPriority.Medium,
            StartDate = DateTime.UtcNow.AddMonths(-5),
            EndDate = DateTime.UtcNow.AddDays(-15),
            Budget = 2400000m,
            ProgressPercentage = 100,
            CreatedAt = DateTime.UtcNow.AddMonths(-5)
        };

        db.Projects.AddRange(projUpi, projSuperApp, projBrand, projDesign, projCompliance, projPayroll);
        await db.SaveChangesAsync();

        db.ProjectMembers.AddRange(
            new ProjectMember { ProjectId = projUpi.Id, EmployeeId = mgrEngEmp.Id, RoleInProject = "Lead" },
            new ProjectMember { ProjectId = projUpi.Id, EmployeeId = emp1.Id, RoleInProject = "Contributor" },
            new ProjectMember { ProjectId = projUpi.Id, EmployeeId = emp2.Id, RoleInProject = "DevOps Lead" },
            new ProjectMember { ProjectId = projUpi.Id, EmployeeId = emp3.Id, RoleInProject = "Backend Architect" },
            new ProjectMember { ProjectId = projUpi.Id, EmployeeId = emp8.Id, RoleInProject = "QA Lead" },
            new ProjectMember { ProjectId = projSuperApp.Id, EmployeeId = mgrEngEmp.Id, RoleInProject = "Lead" },
            new ProjectMember { ProjectId = projSuperApp.Id, EmployeeId = emp1.Id, RoleInProject = "Frontend Lead" },
            new ProjectMember { ProjectId = projSuperApp.Id, EmployeeId = emp3.Id, RoleInProject = "API Lead" },
            new ProjectMember { ProjectId = projSuperApp.Id, EmployeeId = emp4.Id, RoleInProject = "UX Reviewer" },
            new ProjectMember { ProjectId = projBrand.Id, EmployeeId = mgrMktEmp.Id, RoleInProject = "Lead" },
            new ProjectMember { ProjectId = projBrand.Id, EmployeeId = emp5.Id, RoleInProject = "Campaign Manager" },
            new ProjectMember { ProjectId = projDesign.Id, EmployeeId = mgrPrdEmp.Id, RoleInProject = "Lead" },
            new ProjectMember { ProjectId = projDesign.Id, EmployeeId = emp4.Id, RoleInProject = "Design Lead" },
            new ProjectMember { ProjectId = projDesign.Id, EmployeeId = emp1.Id, RoleInProject = "UI Integrator" },
            new ProjectMember { ProjectId = projCompliance.Id, EmployeeId = mgrOpsEmp.Id, RoleInProject = "Lead" },
            new ProjectMember { ProjectId = projCompliance.Id, EmployeeId = emp9.Id, RoleInProject = "Security Analyst" },
            new ProjectMember { ProjectId = projPayroll.Id, EmployeeId = emp7.Id, RoleInProject = "Finance Lead" },
            new ProjectMember { ProjectId = projPayroll.Id, EmployeeId = emp6.Id, RoleInProject = "HR Reviewer" }
        );
        await db.SaveChangesAsync();

        // 3.1 Project Milestones
        db.Milestones.AddRange(
            new Milestone { ProjectId = projUpi.Id, Title = "Azure India Central VPC & AKS Setup", Description = "Provision Mumbai & Pune disaster-recovery clusters.", DueDate = DateTime.UtcNow.AddMonths(-1), Status = "Completed" },
            new Milestone { ProjectId = projUpi.Id, Title = "Core Settlement Microservices Porting", Description = "Complete .NET 8 migration with SQL Server AlwaysOn.", DueDate = DateTime.UtcNow.AddDays(12), Status = "InProgress" },
            new Milestone { ProjectId = projUpi.Id, Title = "CERT-In Security Audit & Cutover", Description = "External penetration testing and production switch.", DueDate = DateTime.UtcNow.AddMonths(2), Status = "Pending" },
            new Milestone { ProjectId = projSuperApp.Id, Title = "Role-Based Portals & JWT Auth", Description = "Admin, Manager, and Employee portals live.", DueDate = DateTime.UtcNow.AddDays(-15), Status = "Completed" },
            new Milestone { ProjectId = projSuperApp.Id, Title = "Kanban Board & Document Vault Release", Description = "Drag-and-drop Kanban and binary file versioning.", DueDate = DateTime.UtcNow.AddDays(18), Status = "InProgress" },
            new Milestone { ProjectId = projBrand.Id, Title = "Brand Guidelines & Digital Kit", Description = "Publish pan-India corporate media assets.", DueDate = DateTime.UtcNow.AddDays(-7), Status = "Completed" },
            new Milestone { ProjectId = projDesign.Id, Title = "Chart.js Dashboard Token Library", Description = "Finalize chart color palettes and typography.", DueDate = DateTime.UtcNow.AddDays(25), Status = "InProgress" },
            new Milestone { ProjectId = projCompliance.Id, Title = "DPDP Data Mapping & Consent Audit", Description = "Map all PII columns across SQL Server tables.", DueDate = DateTime.UtcNow.AddMonths(1), Status = "Pending" }
        );
        await db.SaveChangesAsync();

        // 4. Tasks (Balanced across To Do, In Progress, Under Review, Completed)
        var tasks = new List<TaskItem>
        {
            new TaskItem { Title = "Implement JWT Refresh Token Rotation", Description = "Secure token rotation with revocable refresh tokens and audit logging.", ProjectId = projUpi.Id, AssigneeId = emp1.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.Completed, Priority = TaskPriority.Urgent, DueDate = DateTime.UtcNow.AddDays(-5), EstimatedHours = 16, ActualHours = 14, CompletedAt = DateTime.UtcNow.AddDays(-4), Notes = "Tested across all 3 portals." },
            new TaskItem { Title = "Configure Azure Central India Ingress & WAF", Description = "Setup TLS 1.3 termination and rate limiting for payment gateways.", ProjectId = projUpi.Id, AssigneeId = emp2.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.InProgress, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(4), EstimatedHours = 20, ActualHours = 11 },
            new TaskItem { Title = "Optimize SQL Server Indexing on Transactions", Description = "Add covering indexes for high-volume UPI reconciliation queries.", ProjectId = projUpi.Id, AssigneeId = emp3.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.InReview, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(2), EstimatedHours = 12, ActualHours = 10, Notes = "Query latency dropped from 420ms to 28ms." },
            new TaskItem { Title = "Write Playwright E2E Suite for Settlement API", Description = "Automated regression tests for success, timeout, and rollback flows.", ProjectId = projUpi.Id, AssigneeId = emp8.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(9), EstimatedHours = 18, ActualHours = 0 },
            new TaskItem { Title = "Build Interactive Drag-and-Drop Kanban Board", Description = "4-column CDK Kanban board synced with task status API.", ProjectId = projSuperApp.Id, AssigneeId = emp1.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.Completed, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(-2), EstimatedHours = 14, ActualHours = 13, CompletedAt = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Title = "Implement Document Vault Binary Versioning", Description = "Multipart file uploads stored on disk with version history tracking.", ProjectId = projSuperApp.Id, AssigneeId = emp3.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.InReview, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(3), EstimatedHours = 16, ActualHours = 15 },
            new TaskItem { Title = "Integrate Chart.js Analytics on Dashboards", Description = "Bar and Doughnut charts for department workloads and task velocity.", ProjectId = projSuperApp.Id, AssigneeId = emp1.Id, CreatorId = mgrEngEmp.Id, Status = TaskItemStatus.InProgress, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(6), EstimatedHours = 10, ActualHours = 5 },
            new TaskItem { Title = "Design Mobile Responsive Sidebar & Cards", Description = "Ensure smooth layout transitions on tablets and mobile viewports.", ProjectId = projSuperApp.Id, AssigneeId = emp4.Id, CreatorId = mgrPrdEmp.Id, Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(8), EstimatedHours = 12, ActualHours = 0 },
            new TaskItem { Title = "Publish Bengaluru & Mumbai Keynote Decks", Description = "Prepare Q4 enterprise summit presentation slides and case studies.", ProjectId = projBrand.Id, AssigneeId = emp5.Id, CreatorId = mgrMktEmp.Id, Status = TaskItemStatus.InProgress, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(5), EstimatedHours = 16, ActualHours = 8 },
            new TaskItem { Title = "Launch LinkedIn & Search Lead Campaign", Description = "Target Indian mid-market CIOs and Engineering VPs.", ProjectId = projBrand.Id, AssigneeId = emp5.Id, CreatorId = mgrMktEmp.Id, Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(10), EstimatedHours = 10, ActualHours = 0 },
            new TaskItem { Title = "Audit Contrast Ratios for Portal Themes", Description = "Verify Indigo, Sky, and Emerald palettes pass WCAG AA contrast.", ProjectId = projDesign.Id, AssigneeId = emp4.Id, CreatorId = mgrPrdEmp.Id, Status = TaskItemStatus.Completed, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(-6), EstimatedHours = 8, ActualHours = 7, CompletedAt = DateTime.UtcNow.AddDays(-5) },
            new TaskItem { Title = "Configure SIEM Log Forwarding for AuditLogs", Description = "Stream Enterprise360 AuditLogs to central security monitoring.", ProjectId = projCompliance.Id, AssigneeId = emp9.Id, CreatorId = mgrOpsEmp.Id, Status = TaskItemStatus.InProgress, Priority = TaskPriority.Urgent, DueDate = DateTime.UtcNow.AddDays(3), EstimatedHours = 14, ActualHours = 6 },
            new TaskItem { Title = "Verify Employee PII Encryption at Rest", Description = "Enable Transparent Data Encryption (TDE) on SQL Server DB.", ProjectId = projCompliance.Id, AssigneeId = emp9.Id, CreatorId = mgrOpsEmp.Id, Status = TaskItemStatus.ToDo, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(12), EstimatedHours = 12, ActualHours = 0 },
            new TaskItem { Title = "Reconcile FY26-27 Q3 Departmental Budgets", Description = "Verify ENG, PRD, MKT, and OPS quarterly spend against allocation.", ProjectId = projPayroll.Id, AssigneeId = emp7.Id, CreatorId = adminEmp.Id, Status = TaskItemStatus.Completed, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(-10), EstimatedHours = 10, ActualHours = 9, CompletedAt = DateTime.UtcNow.AddDays(-9) }
        };

        db.Tasks.AddRange(tasks);
        await db.SaveChangesAsync();

        // 4.1 Task Comments
        db.TaskComments.AddRange(
            new TaskComment { TaskId = tasks[0].Id, AuthorId = emp1.Id, CommentText = "Implemented 7-day refresh token rotation with automatic reuse revocation.", CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new TaskComment { TaskId = tasks[0].Id, AuthorId = mgrEngEmp.Id, CommentText = "Great work Priya. Verified all 401 retry flows in Angular.", CreatedAt = DateTime.UtcNow.AddDays(-4) },
            new TaskComment { TaskId = tasks[2].Id, AuthorId = emp3.Id, CommentText = "Added composite index on (ProjectId, Status, DueDate). Execution plan is clean.", CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new TaskComment { TaskId = tasks[2].Id, AuthorId = mgrEngEmp.Id, CommentText = "Reviewing the migration script today before staging deploy.", CreatedAt = DateTime.UtcNow.AddHours(-12) },
            new TaskComment { TaskId = tasks[5].Id, AuthorId = emp3.Id, CommentText = "Binary uploads now stored securely outside wwwroot with MIME validation.", CreatedAt = DateTime.UtcNow.AddHours(-6) },
            new TaskComment { TaskId = tasks[6].Id, AuthorId = emp1.Id, CommentText = "Admin and Manager dashboard charts are wired to live API metrics.", CreatedAt = DateTime.UtcNow.AddHours(-3) }
        );
        await db.SaveChangesAsync();

        // 5. Meetings
        var m1 = new Meeting
        {
            Title = "Bengaluru & Hyderabad Engineering Sync",
            Description = "Weekly architecture review for UPI Cloud Migration & SuperApp milestones.",
            OrganizerId = mgrEngEmp.Id,
            StartTime = DateTime.UtcNow.AddDays(1).Date.AddHours(11),
            EndTime = DateTime.UtcNow.AddDays(1).Date.AddHours(12),
            Location = "Bengaluru Boardroom 4A / MS Teams",
            MeetingLink = "https://teams.microsoft.com/l/meetup-join/bharattech-eng-sync",
            Status = MeetingStatus.Scheduled
        };

        var m2 = new Meeting
        {
            Title = "Pan-India Q4 Marketing & Brand Review",
            Description = "Review Mumbai/Delhi enterprise campaign metrics and keynote assets.",
            OrganizerId = mgrMktEmp.Id,
            StartTime = DateTime.UtcNow.AddDays(2).Date.AddHours(15),
            EndTime = DateTime.UtcNow.AddDays(2).Date.AddHours(16),
            Location = "Mumbai BKC Conf Room / Zoom",
            MeetingLink = "https://zoom.us/j/bharattech-mkt-q4",
            Status = MeetingStatus.Scheduled
        };

        var m3 = new Meeting
        {
            Title = "DPDP Act & ISO 27001 Readiness Briefing",
            Description = "Review security audit checklist and SQL Server encryption status.",
            OrganizerId = mgrOpsEmp.Id,
            StartTime = DateTime.UtcNow.AddDays(3).Date.AddHours(10),
            EndTime = DateTime.UtcNow.AddDays(3).Date.AddHours(11),
            Location = "Hyderabad HITEC Conf / Google Meet",
            MeetingLink = "https://meet.google.com/bharattech-sec-audit",
            Status = MeetingStatus.Scheduled
        };

        var m4 = new Meeting
        {
            Title = "Design System & UI/UX Walkthrough",
            Description = "Demo Chart.js analytics and Kanban interactions across portals.",
            OrganizerId = mgrPrdEmp.Id,
            StartTime = DateTime.UtcNow.AddDays(4).Date.AddHours(16),
            EndTime = DateTime.UtcNow.AddDays(4).Date.AddHours(17),
            Location = "Pune Hinjewadi Studio / MS Teams",
            MeetingLink = "https://teams.microsoft.com/l/meetup-join/bharattech-design",
            Status = MeetingStatus.Scheduled
        };

        var m5 = new Meeting
        {
            Title = "BharatTech Q3 All-Hands Townhall",
            Description = "CEO & Leadership update on UPI cloud launch and pan-India hiring.",
            OrganizerId = adminEmp.Id,
            StartTime = DateTime.UtcNow.AddDays(-5).Date.AddHours(17),
            EndTime = DateTime.UtcNow.AddDays(-5).Date.AddHours(18),
            Location = "Main Auditorium, Bengaluru / Hybrid Stream",
            MeetingLink = "https://teams.microsoft.com/l/meetup-join/bharattech-townhall",
            Status = MeetingStatus.Completed
        };

        var m6 = new Meeting
        {
            Title = "FY26-27 Budget & TDS Reconciliation Sync",
            Description = "Quarterly financial review with Finance and HR leads.",
            OrganizerId = emp7.Id,
            StartTime = DateTime.UtcNow.AddDays(5).Date.AddHours(11),
            EndTime = DateTime.UtcNow.AddDays(5).Date.AddHours(12),
            Location = "Gurugram Cyber City / Zoom",
            MeetingLink = "https://zoom.us/j/bharattech-fin-sync",
            Status = MeetingStatus.Scheduled
        };

        db.Meetings.AddRange(m1, m2, m3, m4, m5, m6);
        await db.SaveChangesAsync();

        db.MeetingAttendees.AddRange(
            new MeetingAttendee { MeetingId = m1.Id, EmployeeId = mgrEngEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m1.Id, EmployeeId = emp1.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m1.Id, EmployeeId = emp2.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m1.Id, EmployeeId = emp3.Id, Status = AttendeeStatus.Pending },
            new MeetingAttendee { MeetingId = m2.Id, EmployeeId = mgrMktEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m2.Id, EmployeeId = emp5.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m3.Id, EmployeeId = mgrOpsEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m3.Id, EmployeeId = emp9.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m3.Id, EmployeeId = adminEmp.Id, Status = AttendeeStatus.Tentative },
            new MeetingAttendee { MeetingId = m4.Id, EmployeeId = mgrPrdEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m4.Id, EmployeeId = emp4.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m4.Id, EmployeeId = emp1.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m5.Id, EmployeeId = adminEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m5.Id, EmployeeId = mgrEngEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m5.Id, EmployeeId = mgrMktEmp.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m5.Id, EmployeeId = emp1.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m6.Id, EmployeeId = emp7.Id, Status = AttendeeStatus.Accepted },
            new MeetingAttendee { MeetingId = m6.Id, EmployeeId = emp6.Id, Status = AttendeeStatus.Accepted }
        );
        await db.SaveChangesAsync();

        // 6. Documents & Multi-Version History
        var docs = new List<Document>
        {
            new Document { Title = "BharatTech Cloud Architecture Blueprint", Description = "Microservices topology, Azure India Central DR, and JWT security boundaries.", FileName = "BharatTech_Cloud_Architecture_v2.pdf", FilePath = "/documents/arch_v2.pdf", FileSizeBytes = 3450200, FileType = "PDF", Category = "Architecture", DepartmentId = deptEng.Id, ProjectId = projUpi.Id, MeetingId = m1.Id, UploadedById = mgrEngEmp.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new Document { Title = "India DPDP Act & Information Security Policy", Description = "Mandatory data privacy and access control guidelines for all BharatTech staff.", FileName = "DPDP_Security_Policy_2026_v2.pdf", FilePath = "/documents/dpdp_policy_v2.pdf", FileSizeBytes = 1280400, FileType = "PDF", Category = "Policy", DepartmentId = deptOps.Id, ProjectId = projCompliance.Id, MeetingId = m3.Id, UploadedById = adminEmp.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-35) },
            new Document { Title = "Employee Handbook & Leave Policy (India)", Description = "National holidays, hybrid work guidelines, and medical insurance benefits.", FileName = "BharatTech_Employee_Handbook_2026.pdf", FilePath = "/documents/handbook_2026.pdf", FileSizeBytes = 2150000, FileType = "PDF", Category = "Policy", DepartmentId = deptHR.Id, UploadedById = emp6.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-45) },
            new Document { Title = "Q4 Pan-India Brand & Media Kit", Description = "High-res BharatTech logos, typography specs, and enterprise deck templates.", FileName = "BharatTech_Brand_Kit_Q4.zip", FilePath = "/documents/brand_kit_q4.zip", FileSizeBytes = 18450000, FileType = "ZIP", Category = "Roadmap", DepartmentId = deptMkt.Id, ProjectId = projBrand.Id, MeetingId = m2.Id, UploadedById = mgrMktEmp.Id, IsPublic = false, CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new Document { Title = "FY26-27 Q3 Financial & Budget Summary", Description = "Departmental budget utilization and capital expenditure report.", FileName = "FY26_Q3_Budget_Summary.xlsx", FilePath = "/documents/fy26_q3_budget.xlsx", FileSizeBytes = 845000, FileType = "XLSX", Category = "Report", DepartmentId = deptFin.Id, ProjectId = projPayroll.Id, MeetingId = m6.Id, UploadedById = emp7.Id, IsPublic = false, CreatedAt = DateTime.UtcNow.AddDays(-7) },
            new Document { Title = "JWT Refresh Token Sequence & Threat Model", Description = "Detailed attachment for token rotation task and security review.", FileName = "JWT_Rotation_Threat_Model.pdf", FilePath = "/documents/jwt_threat_model.pdf", FileSizeBytes = 640000, FileType = "PDF", Category = "Architecture", DepartmentId = deptEng.Id, ProjectId = projUpi.Id, TaskId = tasks[0].Id, UploadedById = emp1.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-6) },
            new Document { Title = "SQL Server Indexing Benchmark Report", Description = "Before/after execution plan metrics for UPI reconciliation queries.", FileName = "SQL_Indexing_Benchmarks.docx", FilePath = "/documents/sql_benchmarks.docx", FileSizeBytes = 512000, FileType = "DOCX", Category = "Report", DepartmentId = deptEng.Id, ProjectId = projUpi.Id, TaskId = tasks[2].Id, UploadedById = emp3.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Document { Title = "WCAG 2.1 Accessibility Contrast Matrix", Description = "Color token contrast verification across Admin, Manager, and Employee portals.", FileName = "WCAG_Contrast_Matrix.xlsx", FilePath = "/documents/wcag_matrix.xlsx", FileSizeBytes = 320000, FileType = "XLSX", Category = "General", DepartmentId = deptPrd.Id, ProjectId = projDesign.Id, TaskId = tasks[10].Id, UploadedById = emp4.Id, IsPublic = true, CreatedAt = DateTime.UtcNow.AddDays(-5) }
        };

        db.Documents.AddRange(docs);
        await db.SaveChangesAsync();

        foreach (var doc in docs)
        {
            db.DocumentVersions.Add(new DocumentVersion
            {
                DocumentId = doc.Id,
                VersionNumber = 1,
                FileName = doc.FileName.Replace("_v2", "_v1"),
                FilePath = doc.FilePath.Replace("_v2", "_v1"),
                FileSizeBytes = (long)(doc.FileSizeBytes * 0.9),
                UploadedById = doc.UploadedById,
                ChangeSummary = "Initial draft release",
                UploadedAt = doc.CreatedAt.AddDays(-3)
            });
        }
        // Add v2 revisions for Architecture Blueprint & DPDP Policy
        db.DocumentVersions.AddRange(
            new DocumentVersion { DocumentId = docs[0].Id, VersionNumber = 2, FileName = docs[0].FileName, FilePath = docs[0].FilePath, FileSizeBytes = docs[0].FileSizeBytes, UploadedById = emp3.Id, ChangeSummary = "Added Azure Central India DR failover topology", UploadedAt = docs[0].CreatedAt },
            new DocumentVersion { DocumentId = docs[1].Id, VersionNumber = 2, FileName = docs[1].FileName, FilePath = docs[1].FilePath, FileSizeBytes = docs[1].FileSizeBytes, UploadedById = mgrOpsEmp.Id, ChangeSummary = "Updated consent retention schedule per DPDP rules", UploadedAt = docs[1].CreatedAt }
        );
        await db.SaveChangesAsync();

        // 7. Notifications (Across Admin, Managers, and Employees)
        db.Notifications.AddRange(
            new Notification { UserId = emp1User.Id, Title = "New Task Assigned", Message = "Rohan Deshmukh assigned 'Integrate Chart.js Analytics on Dashboards' to you.", Type = NotificationType.Info, LinkUrl = "/employee/tasks", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-3) },
            new Notification { UserId = emp1User.Id, Title = "Meeting Invitation", Message = "You are invited to 'Bengaluru & Hyderabad Engineering Sync' tomorrow at 11:00 AM.", Type = NotificationType.Info, LinkUrl = "/employee/meetings", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-6) },
            new Notification { UserId = emp2User.Id, Title = "Task Due Soon", Message = "'Configure Azure Central India Ingress & WAF' is due in 4 days.", Type = NotificationType.Warning, LinkUrl = "/employee/tasks", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-10) },
            new Notification { UserId = emp3User.Id, Title = "Comment Mention", Message = "Rohan Deshmukh commented on 'Optimize SQL Server Indexing on Transactions'.", Type = NotificationType.Info, LinkUrl = "/employee/tasks", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-5) },
            new Notification { UserId = emp4User.Id, Title = "Design Walkthrough Scheduled", Message = "Vikram Mehta scheduled 'Design System & UI/UX Walkthrough' for this week.", Type = NotificationType.Info, LinkUrl = "/employee/meetings", IsRead = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Notification { UserId = emp5User.Id, Title = "Campaign Asset Approved", Message = "Sneha Iyer approved 'Q4 Pan-India Brand & Media Kit'.", Type = NotificationType.Success, LinkUrl = "/employee/documents", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-12) },
            new Notification { UserId = mgrEngUser.Id, Title = "Task Ready for Review", Message = "Siddharth Joshi moved 'Optimize SQL Server Indexing on Transactions' to In Review.", Type = NotificationType.Success, LinkUrl = "/manager/tasks", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-8) },
            new Notification { UserId = mgrMktUser.Id, Title = "Budget Utilization Update", Message = "Marketing & Growth Q3 budget report has been uploaded by Finance.", Type = NotificationType.Info, LinkUrl = "/manager/documents", IsRead = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Notification { UserId = mgrPrdUser.Id, Title = "Milestone Completed", Message = "Ananya Nair completed 'Audit Contrast Ratios for Portal Themes'.", Type = NotificationType.Success, LinkUrl = "/manager/projects", IsRead = true, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Notification { UserId = mgrOpsUser.Id, Title = "Security Audit Reminder", Message = "DPDP Act & ISO 27001 Readiness Briefing is in 3 days.", Type = NotificationType.Warning, LinkUrl = "/manager/meetings", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-14) },
            new Notification { UserId = adminUser.Id, Title = "Compliance Milestone Alert", Message = "ISO 27001 & DPDP Act Compliance Audit is scheduled for Q1.", Type = NotificationType.Warning, LinkUrl = "/admin/projects", IsRead = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Notification { UserId = adminUser.Id, Title = "System Health Optimal", Message = "SQL Server LocalDB and JWT services are operating normally.", Type = NotificationType.Success, LinkUrl = "/admin/dashboard", IsRead = true, CreatedAt = DateTime.UtcNow.AddDays(-2) }
        );
        await db.SaveChangesAsync();

        // 8. Audit Logs
        db.AuditLogs.AddRange(
            new AuditLog { UserId = adminUser.Id, UserEmail = adminUser.Email, Action = "SYSTEM_INITIALIZED", EntityName = "System", EntityId = "1", Details = "BharatTech Enterprise360 SQL Server database initialized and seeded.", IpAddress = "127.0.0.1", Timestamp = DateTime.UtcNow.AddDays(-30) },
            new AuditLog { UserId = adminUser.Id, UserEmail = adminUser.Email, Action = "CREATE_DEPARTMENT", EntityName = "Department", EntityId = deptEng.Id.ToString(), Details = "Created department 'Engineering & Cloud' (ENG) at Bengaluru.", IpAddress = "127.0.0.1", Timestamp = DateTime.UtcNow.AddDays(-25) },
            new AuditLog { UserId = adminUser.Id, UserEmail = adminUser.Email, Action = "CREATE_USER", EntityName = "User", EntityId = mgrEngUser.Id.ToString(), Details = "Created user account rohan.deshmukh@bharattech.in with role Manager.", IpAddress = "127.0.0.1", Timestamp = DateTime.UtcNow.AddDays(-24) },
            new AuditLog { UserId = mgrEngUser.Id, UserEmail = mgrEngUser.Email, Action = "CREATE_PROJECT", EntityName = "Project", EntityId = projUpi.Id.ToString(), Details = "Created project 'UPI & Core Banking Cloud Migration'.", IpAddress = "10.20.4.12", Timestamp = DateTime.UtcNow.AddDays(-20) },
            new AuditLog { UserId = mgrEngUser.Id, UserEmail = mgrEngUser.Email, Action = "CREATE_MILESTONE", EntityName = "Milestone", EntityId = "1", Details = "Added milestone 'Azure India Central VPC & AKS Setup'.", IpAddress = "10.20.4.12", Timestamp = DateTime.UtcNow.AddDays(-15) },
            new AuditLog { UserId = mgrEngUser.Id, UserEmail = mgrEngUser.Email, Action = "CREATE_TASK", EntityName = "Task", EntityId = tasks[0].Id.ToString(), Details = "Assigned 'Implement JWT Refresh Token Rotation' to Priya Sharma.", IpAddress = "10.20.4.12", Timestamp = DateTime.UtcNow.AddDays(-12) },
            new AuditLog { UserId = emp1User.Id, UserEmail = emp1User.Email, Action = "UPDATE_TASK_STATUS", EntityName = "Task", EntityId = tasks[0].Id.ToString(), Details = "Completed 'Implement JWT Refresh Token Rotation'.", IpAddress = "10.20.5.88", Timestamp = DateTime.UtcNow.AddDays(-4) },
            new AuditLog { UserId = emp3User.Id, UserEmail = emp3User.Email, Action = "UPLOAD_DOCUMENT_VERSION", EntityName = "DocumentVersion", EntityId = "1", Details = "Uploaded v2 for 'BharatTech Cloud Architecture Blueprint'.", IpAddress = "10.20.5.94", Timestamp = DateTime.UtcNow.AddDays(-3) },
            new AuditLog { UserId = mgrOpsUser.Id, UserEmail = mgrOpsUser.Email, Action = "CREATE_MEETING", EntityName = "Meeting", EntityId = m3.Id.ToString(), Details = "Scheduled 'DPDP Act & ISO 27001 Readiness Briefing'.", IpAddress = "10.20.6.15", Timestamp = DateTime.UtcNow.AddDays(-2) },
            new AuditLog { UserId = adminUser.Id, UserEmail = adminUser.Email, Action = "UPDATE_SETTING", EntityName = "SystemSetting", EntityId = "CompanyName", Details = "Verified corporate identity setting for BharatTech Enterprise Solutions Pvt. Ltd.", IpAddress = "127.0.0.1", Timestamp = DateTime.UtcNow.AddDays(-1) }
        );
        await db.SaveChangesAsync();

        // 9. System Settings (All 4 Categories: General, Security, Notification, Workflow)
        db.SystemSettings.AddRange(
            new SystemSetting { Key = "CompanyName", Value = "BharatTech Enterprise Solutions Pvt. Ltd.", Description = "Global organization legal name", Category = "General" },
            new SystemSetting { Key = "Headquarters", Value = "Bengaluru & Ahmedabad (GIFT City), India", Description = "Primary corporate headquarters", Category = "General" },
            new SystemSetting { Key = "Currency", Value = "INR (₹)", Description = "Default financial reporting currency", Category = "General" },
            new SystemSetting { Key = "MaxUploadSizeMB", Value = "50", Description = "Maximum file size permitted for document repository", Category = "General" },
            new SystemSetting { Key = "SessionTimeoutMinutes", Value = "120", Description = "JWT access token timeout duration in minutes", Category = "Security" },
            new SystemSetting { Key = "PasswordMinLength", Value = "8", Description = "Minimum required characters for user passwords", Category = "Security" },
            new SystemSetting { Key = "MfaRequired", Value = "Optional", Description = "Multi-Factor Authentication policy for enterprise logins", Category = "Security" },
            new SystemSetting { Key = "EnableTaskAssignmentAlerts", Value = "True", Description = "Auto-notify employees when tasks are assigned or moved", Category = "Notification" },
            new SystemSetting { Key = "EnableMeetingInvites", Value = "True", Description = "Send portal notifications for new meeting schedules", Category = "Notification" },
            new SystemSetting { Key = "KanbanDefaultView", Value = "Kanban", Description = "Default task tracker layout (Kanban or Table)", Category = "Workflow" }
        );
        await db.SaveChangesAsync();

        // 10. Refresh Tokens (Sample initial session history)
        db.RefreshTokens.AddRange(
            new RefreshToken { UserId = adminUser.Id, Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()), Expires = DateTime.UtcNow.AddDays(7), Created = DateTime.UtcNow.AddHours(-2), CreatedByIp = "127.0.0.1" },
            new RefreshToken { UserId = mgrEngUser.Id, Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()), Expires = DateTime.UtcNow.AddDays(7), Created = DateTime.UtcNow.AddHours(-5), CreatedByIp = "10.20.4.12" },
            new RefreshToken { UserId = emp1User.Id, Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()), Expires = DateTime.UtcNow.AddDays(7), Created = DateTime.UtcNow.AddDays(-1), CreatedByIp = "10.20.5.88", Revoked = DateTime.UtcNow.AddHours(-12), RevokedByIp = "10.20.5.88" }
        );
        await db.SaveChangesAsync();
    }

    private static User CreateUser(string email, string password, string firstName, string lastName, string role, int deptId, string position, IPasswordHasher hasher, int monthsAgo)
    {
        return new User
        {
            Email = email,
            PasswordHash = hasher.HashPassword(password),
            FirstName = firstName,
            LastName = lastName,
            Role = role,
            DepartmentId = deptId,
            Position = position,
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddMonths(monthsAgo)
        };
    }

    private static Employee CreateEmp(string code, User user, string phone, decimal salary, int? managerId, string location, string skills, string bio, int monthsHireAgo)
    {
        return new Employee
        {
            Code = code,
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = phone,
            DepartmentId = user.DepartmentId,
            Position = user.Position ?? "Team Member",
            HireDate = DateTime.UtcNow.AddMonths(monthsHireAgo),
            Status = EmployeeStatus.Active,
            Salary = salary,
            ManagerId = managerId,
            Location = location,
            Skills = skills,
            Bio = bio
        };
    }
}
