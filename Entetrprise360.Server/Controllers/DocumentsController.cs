using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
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
public class DocumentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditLogService _auditLog;
    private readonly IWebHostEnvironment _env;

    public DocumentsController(
        ApplicationDbContext db,
        ICurrentUserService currentUser,
        IAuditLogService auditLog,
        IWebHostEnvironment env)
    {
        _db = db;
        _currentUser = currentUser;
        _auditLog = auditLog;
        _env = env;
    }

    private string GetStorageDirectory()
    {
        var dir = Path.Combine(_env.ContentRootPath, "Storage", "Documents");
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        return dir;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DocumentDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] int? departmentId,
        [FromQuery] int? projectId)
    {
        var query = _db.Documents
            .Include(d => d.Department)
            .Include(d => d.Project)
            .Include(d => d.UploadedBy)
            .AsQueryable();

        // Data scoping
        if (_currentUser.IsEmployee)
        {
            var empId = _currentUser.EmployeeId;
            var deptId = _currentUser.DepartmentId;
            var myProjectIds = empId.HasValue
                ? await _db.ProjectMembers.Where(pm => pm.EmployeeId == empId.Value).Select(pm => pm.ProjectId).ToListAsync()
                : new List<int>();

            query = query.Where(d => d.IsPublic ||
                                     (empId.HasValue && d.UploadedById == empId.Value) ||
                                     (deptId.HasValue && d.DepartmentId == deptId.Value) ||
                                     (d.ProjectId.HasValue && myProjectIds.Contains(d.ProjectId.Value)));
        }
        else if (_currentUser.IsManager)
        {
            var deptId = _currentUser.DepartmentId;
            var mgrEmpId = _currentUser.EmployeeId;
            query = query.Where(d => d.IsPublic ||
                                     (mgrEmpId.HasValue && d.UploadedById == mgrEmpId.Value) ||
                                     (deptId.HasValue && d.DepartmentId == deptId.Value) ||
                                     (d.Project != null && (d.Project.ManagerId == mgrEmpId || d.Project.DepartmentId == deptId)));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d => d.Title.ToLower().Contains(term) || d.FileName.ToLower().Contains(term) || (d.Description != null && d.Description.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(d => d.Category.ToLower() == category.Trim().ToLower());
        }

        if (departmentId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == departmentId.Value);
        }

        if (projectId.HasValue)
        {
            query = query.Where(d => d.ProjectId == projectId.Value);
        }

        var documents = await query
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DocumentDto
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description,
                FileName = d.FileName,
                FilePath = d.FilePath,
                FileSizeBytes = d.FileSizeBytes,
                FileType = d.FileType,
                Category = d.Category,
                DepartmentId = d.DepartmentId,
                DepartmentName = d.Department != null ? d.Department.Name : null,
                ProjectId = d.ProjectId,
                ProjectName = d.Project != null ? d.Project.Name : null,
                TaskId = d.TaskId,
                MeetingId = d.MeetingId,
                UploadedById = d.UploadedById,
                UploadedByName = d.UploadedBy != null ? $"{d.UploadedBy.FirstName} {d.UploadedBy.LastName}".Trim() : "System",
                IsPublic = d.IsPublic,
                CreatedAt = d.CreatedAt,
                Versions = d.Versions.OrderByDescending(v => v.VersionNumber).Select(v => new DocumentVersionDto
                {
                    Id = v.Id,
                    DocumentId = v.DocumentId,
                    VersionNumber = v.VersionNumber,
                    FileName = v.FileName,
                    FilePath = v.FilePath,
                    FileSizeBytes = v.FileSizeBytes,
                    UploadedById = v.UploadedById,
                    UploadedByName = v.UploadedBy != null ? $"{v.UploadedBy.FirstName} {v.UploadedBy.LastName}".Trim() : "Staff",
                    ChangeSummary = v.ChangeSummary,
                    UploadedAt = v.UploadedAt
                }).ToList()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<DocumentDto>>.Ok(documents));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DocumentDto>>> GetById(int id)
    {
        var document = await _db.Documents
            .Include(d => d.Department)
            .Include(d => d.Project)
            .Include(d => d.Task)
            .Include(d => d.Meeting)
            .Include(d => d.UploadedBy)
            .Include(d => d.Versions)
                .ThenInclude(v => v.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            return NotFound(ApiResponse<DocumentDto>.Fail("Document not found"));
        }

        var dto = new DocumentDto
        {
            Id = document.Id,
            Title = document.Title,
            Description = document.Description,
            FileName = document.FileName,
            FilePath = document.FilePath,
            FileSizeBytes = document.FileSizeBytes,
            FileType = document.FileType,
            Category = document.Category,
            DepartmentId = document.DepartmentId,
            DepartmentName = document.Department != null ? document.Department.Name : null,
            ProjectId = document.ProjectId,
            ProjectName = document.Project != null ? document.Project.Name : null,
            TaskId = document.TaskId,
            TaskTitle = document.Task?.Title,
            MeetingId = document.MeetingId,
            MeetingTitle = document.Meeting?.Title,
            UploadedById = document.UploadedById,
            UploadedByName = document.UploadedBy != null ? $"{document.UploadedBy.FirstName} {document.UploadedBy.LastName}".Trim() : "System",
            IsPublic = document.IsPublic,
            CreatedAt = document.CreatedAt,
            Versions = document.Versions.OrderByDescending(v => v.VersionNumber).Select(v => new DocumentVersionDto
            {
                Id = v.Id,
                DocumentId = v.DocumentId,
                VersionNumber = v.VersionNumber,
                FileName = v.FileName,
                FilePath = v.FilePath,
                FileSizeBytes = v.FileSizeBytes,
                UploadedById = v.UploadedById,
                UploadedByName = v.UploadedBy != null ? $"{v.UploadedBy.FirstName} {v.UploadedBy.LastName}".Trim() : "Staff",
                ChangeSummary = v.ChangeSummary,
                UploadedAt = v.UploadedAt
            }).ToList()
        };

        return Ok(ApiResponse<DocumentDto>.Ok(dto));
    }

    [HttpPost]
    [RequestSizeLimit(52_428_800)] // 50 MB limit
    public async Task<ActionResult<ApiResponse<DocumentDto>>> Create([FromForm] UploadDocumentFormDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(ApiResponse<DocumentDto>.Fail("Document title is required."));
        }

        if (request.File == null || request.File.Length == 0)
        {
            return BadRequest(ApiResponse<DocumentDto>.Fail("Please attach a valid non-empty file."));
        }

        var uploaderId = _currentUser.EmployeeId ?? 1;
        var originalFileName = Path.GetFileName(request.File.FileName);
        var storedFileName = $"{Guid.NewGuid()}_{originalFileName}";
        var storageDir = GetStorageDirectory();
        var physicalPath = Path.Combine(storageDir, storedFileName);

        using (var stream = new FileStream(physicalPath, FileMode.Create))
        {
            await request.File.CopyToAsync(stream);
        }

        var ext = Path.GetExtension(originalFileName)?.TrimStart('.').ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(ext)) ext = "FILE";

        var document = new Document
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            FileName = originalFileName,
            FilePath = storedFileName,
            FileSizeBytes = request.File.Length,
            FileType = ext,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category,
            DepartmentId = request.DepartmentId ?? _currentUser.DepartmentId,
            ProjectId = request.ProjectId,
            TaskId = request.TaskId,
            MeetingId = request.MeetingId,
            UploadedById = uploaderId,
            IsPublic = request.IsPublic,
            CreatedAt = DateTime.UtcNow
        };

        _db.Documents.Add(document);
        await _db.SaveChangesAsync();

        var version = new DocumentVersion
        {
            DocumentId = document.Id,
            VersionNumber = 1,
            FileName = document.FileName,
            FilePath = document.FilePath,
            FileSizeBytes = document.FileSizeBytes,
            UploadedById = uploaderId,
            ChangeSummary = "Initial release",
            UploadedAt = DateTime.UtcNow
        };
        _db.DocumentVersions.Add(version);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("UPLOAD_DOCUMENT", "Document", document.Id.ToString(), $"Uploaded document '{document.Title}' ({originalFileName})");

        return CreatedAtAction(nameof(GetById), new { id = document.Id }, ApiResponse<DocumentDto>.Ok(new DocumentDto
        {
            Id = document.Id,
            Title = document.Title,
            FileName = document.FileName,
            FileSizeBytes = document.FileSizeBytes,
            FileType = document.FileType,
            Category = document.Category
        }));
    }

    [HttpPost("{id}/versions")]
    [RequestSizeLimit(52_428_800)]
    public async Task<ActionResult<ApiResponse<DocumentVersionDto>>> UploadVersion(
        int id,
        [FromForm] IFormFile file,
        [FromForm] string? changeSummary)
    {
        var document = await _db.Documents
            .Include(d => d.Versions)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            return NotFound(ApiResponse<DocumentVersionDto>.Fail("Document not found"));
        }

        if (!_currentUser.IsAdmin && !_currentUser.IsManager && document.UploadedById != _currentUser.EmployeeId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<DocumentVersionDto>.Fail("You are not authorized to upload new versions for this document."));
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(ApiResponse<DocumentVersionDto>.Fail("Please attach a valid non-empty file."));
        }

        var uploaderId = _currentUser.EmployeeId ?? 1;
        var originalFileName = Path.GetFileName(file.FileName);
        var storedFileName = $"{Guid.NewGuid()}_{originalFileName}";
        var physicalPath = Path.Combine(GetStorageDirectory(), storedFileName);

        using (var stream = new FileStream(physicalPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var nextVersionNumber = document.Versions.Any() ? document.Versions.Max(v => v.VersionNumber) + 1 : 1;
        var ext = Path.GetExtension(originalFileName)?.TrimStart('.').ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(ext)) ext = "FILE";

        var version = new DocumentVersion
        {
            DocumentId = document.Id,
            VersionNumber = nextVersionNumber,
            FileName = originalFileName,
            FilePath = storedFileName,
            FileSizeBytes = file.Length,
            UploadedById = uploaderId,
            ChangeSummary = string.IsNullOrWhiteSpace(changeSummary) ? $"Version {nextVersionNumber}" : changeSummary.Trim(),
            UploadedAt = DateTime.UtcNow
        };

        document.FileName = originalFileName;
        document.FilePath = storedFileName;
        document.FileSizeBytes = file.Length;
        document.FileType = ext;

        _db.DocumentVersions.Add(version);
        await _db.SaveChangesAsync();

        var uploader = await _db.Employees.FindAsync(uploaderId);
        await _auditLog.LogAsync("UPLOAD_DOCUMENT_VERSION", "DocumentVersion", version.Id.ToString(), $"Uploaded v{nextVersionNumber} for '{document.Title}'");

        return Ok(ApiResponse<DocumentVersionDto>.Ok(new DocumentVersionDto
        {
            Id = version.Id,
            DocumentId = version.DocumentId,
            VersionNumber = version.VersionNumber,
            FileName = version.FileName,
            FilePath = version.FilePath,
            FileSizeBytes = version.FileSizeBytes,
            UploadedById = version.UploadedById,
            UploadedByName = uploader != null ? $"{uploader.FirstName} {uploader.LastName}".Trim() : "Staff",
            ChangeSummary = version.ChangeSummary,
            UploadedAt = version.UploadedAt
        }));
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> Download(int id, [FromQuery] int? versionId)
    {
        var document = await _db.Documents
            .Include(d => d.Versions)
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Document not found"));
        }

        if (!await CanAccessDocumentAsync(document))
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<bool>.Fail("You are not authorized to download this document."));
        }

        string targetFileName = document.FileName;
        string targetFilePath = document.FilePath;

        if (versionId.HasValue)
        {
            var version = document.Versions.FirstOrDefault(v => v.Id == versionId.Value);
            if (version == null)
            {
                return NotFound(ApiResponse<bool>.Fail("Requested document version not found."));
            }
            targetFileName = version.FileName;
            targetFilePath = version.FilePath;
        }

        var physicalPath = Path.Combine(GetStorageDirectory(), Path.GetFileName(targetFilePath));
        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(targetFileName, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        if (System.IO.File.Exists(physicalPath))
        {
            var fileStream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(fileStream, contentType, targetFileName);
        }

        // Graceful fallback for pre-seeded demo records that don't have physical files on disk
        var fallbackContent = $"Enterprise360 Document Repository\nTitle: {document.Title}\nCategory: {document.Category}\nFile: {targetFileName}\n\n{document.Description ?? "Seeded demonstration document."}";
        var bytes = Encoding.UTF8.GetBytes(fallbackContent);
        return File(bytes, "text/plain", Path.ChangeExtension(targetFileName, ".txt"));
    }

    private async Task<bool> CanAccessDocumentAsync(Document document)
    {
        if (_currentUser.IsAdmin || document.IsPublic) return true;

        var empId = _currentUser.EmployeeId;
        var deptId = _currentUser.DepartmentId;

        if (empId.HasValue && document.UploadedById == empId.Value) return true;
        if (deptId.HasValue && document.DepartmentId == deptId.Value) return true;

        if (document.ProjectId.HasValue && empId.HasValue)
        {
            var isMember = await _db.ProjectMembers.AnyAsync(pm => pm.ProjectId == document.ProjectId.Value && pm.EmployeeId == empId.Value);
            if (isMember) return true;

            if (_currentUser.IsManager)
            {
                var isMgr = await _db.Projects.AnyAsync(p => p.Id == document.ProjectId.Value && (p.ManagerId == empId.Value || (deptId.HasValue && p.DepartmentId == deptId.Value)));
                if (isMgr) return true;
            }
        }

        return false;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var document = await _db.Documents
            .Include(d => d.Versions)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (document == null)
        {
            return NotFound(ApiResponse<bool>.Fail("Document not found"));
        }

        if (!_currentUser.IsAdmin && document.UploadedById != _currentUser.EmployeeId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<bool>.Fail("You are not authorized to delete this document."));
        }

        // Clean up physical files on disk
        var storageDir = GetStorageDirectory();
        var pathsToDelete = document.Versions.Select(v => v.FilePath).Append(document.FilePath).Distinct();
        foreach (var relPath in pathsToDelete)
        {
            var phys = Path.Combine(storageDir, Path.GetFileName(relPath));
            if (System.IO.File.Exists(phys))
            {
                System.IO.File.Delete(phys);
            }
        }

        _db.Documents.Remove(document);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync("DELETE_DOCUMENT", "Document", id.ToString(), $"Deleted document '{document.Title}'");

        return Ok(ApiResponse<bool>.Ok(true, "Document deleted successfully."));
    }
}

public class UploadDocumentFormDto
{
    public IFormFile? File { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
    public int? DepartmentId { get; set; }
    public int? ProjectId { get; set; }
    public int? TaskId { get; set; }
    public int? MeetingId { get; set; }
    public bool IsPublic { get; set; }
}
