using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeService.Data;
using ResumeService.Models;
using ResumeService.Services;
using System.Security.Claims;

namespace ResumeService.Controllers
{
    /// <summary>
    /// Exposes endpoints for uploading resumes and retrieving their processing status and extracted data.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ResumesController : ControllerBase
    {
        private readonly ResumeDbContext _dbContext;
        private readonly IFileStorageService _fileStorage;

        public ResumesController(ResumeDbContext dbContext, IFileStorageService fileStorage)
        {
            _dbContext = dbContext;
            _fileStorage = fileStorage;
        }

        /// <summary>
        /// Uploads a resume file (PDF or DOCX). The user must be authenticated.
        /// The service will asynchronously parse the file and extract skills.
        /// </summary>
        [HttpPost("upload")]
        [Authorize]
        [RequestSizeLimit(10 * 1024 * 1024)] // 10 MB limit
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "File is empty" });
            }
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".pdf", ".docx", ".doc", ".txt" };
            if (!allowed.Contains(ext))
            {
                return BadRequest(new { message = "Only PDF, DOCX, DOC, and TXT files are allowed" });
            }

            // Save file and compute hash
            var (path, hash) = await _fileStorage.SaveFileAsync(file);
            // Check for duplicates
            var existing = await _dbContext.Resumes.FirstOrDefaultAsync(r => r.FileHash == hash);
            if (existing != null)
            {
                return Ok(new
                {
                    id = existing.Id,
                    status = existing.Status.ToString(),
                    message = "Duplicate resume detected; returning existing record"
                });
            }

            // Determine userId from claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var resume = new Resume
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FilePath = path,
                FileHash = hash,
                Status = ResumeStatus.Pending,
                ParsedText = string.Empty,
                ExtractedSkills = string.Empty,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.Resumes.Add(resume);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                id = resume.Id,
                status = resume.Status.ToString(),
                message = "Resume uploaded successfully and queued for processing"
            });
        }

        /// <summary>
        /// Gets details of a resume, including parsed text and extracted skills. The user must own the resume or have admin privileges.
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(Guid id)
        {
            var resume = await _dbContext.Resumes.FindAsync(id);
            if (resume == null)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            if (resume.UserId != userId && !roles.Contains("Admin"))
            {
                return Forbid();
            }
            return Ok(new
            {
                id = resume.Id,
                status = resume.Status.ToString(),
                parsed_text = resume.ParsedText,
                extracted_skills = resume.ExtractedSkills.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            });
        }

        /// <summary>
        /// Returns just the current processing status of a resume.
        /// </summary>
        [HttpGet("{id}/status")]
        [Authorize]
        public async Task<IActionResult> GetStatus(Guid id)
        {
            var resume = await _dbContext.Resumes.FindAsync(id);
            if (resume == null)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            if (resume.UserId != userId && !roles.Contains("Admin"))
            {
                return Forbid();
            }
            return Ok(new
            {
                id = resume.Id,
                status = resume.Status.ToString()
            });
        }
    }
}