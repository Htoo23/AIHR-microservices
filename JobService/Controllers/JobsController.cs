using JobService.Data;
using JobService.Models;
using JobService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobService.Controllers
{
    /// <summary>
    /// Provides CRUD operations for job descriptions. Required skills can be automatically extracted from the description.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly JobDbContext _dbContext;
        private readonly ISkillExtractor _skillExtractor;

        public JobsController(JobDbContext dbContext, ISkillExtractor skillExtractor)
        {
            _dbContext = dbContext;
            _skillExtractor = skillExtractor;
        }

        /// <summary>
        /// Lists all jobs with optional pagination.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 20)
        {
            var jobs = await _dbContext.Jobs
                .OrderByDescending(j => j.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return Ok(jobs);
        }

        /// <summary>
        /// Gets a single job by id.
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(Guid id)
        {
            var job = await _dbContext.Jobs.FindAsync(id);
            return job == null ? NotFound() : Ok(job);
        }

        /// <summary>
        /// Creates a new job posting. Only recruiters and admins may call this endpoint.
        /// If required skills are not provided, they will be extracted from the description.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "RecruiterOnly")]
        public async Task<IActionResult> Create([FromBody] JobInput input)
        {
            var job = new Job
            {
                Id = Guid.NewGuid(),
                Title = input.Title,
                Description = input.Description,
                CreatedAt = DateTime.UtcNow
            };
            var requiredSkills = input.RequiredSkills != null && input.RequiredSkills.Any()
                ? input.RequiredSkills
                : _skillExtractor.ExtractSkills(input.Description);
            job.RequiredSkills = string.Join(',', requiredSkills);
            job.NiceToHaveSkills = input.NiceToHaveSkills != null ? string.Join(',', input.NiceToHaveSkills) : string.Empty;
            _dbContext.Jobs.Add(job);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = job.Id }, job);
        }

        /// <summary>
        /// Updates an existing job posting. Only recruiters and admins may call this endpoint.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = "RecruiterOnly")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobInput input)
        {
            var job = await _dbContext.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            job.Title = input.Title;
            job.Description = input.Description;
            var requiredSkills = input.RequiredSkills != null && input.RequiredSkills.Any()
                ? input.RequiredSkills
                : _skillExtractor.ExtractSkills(input.Description);
            job.RequiredSkills = string.Join(',', requiredSkills);
            job.NiceToHaveSkills = input.NiceToHaveSkills != null ? string.Join(',', input.NiceToHaveSkills) : string.Empty;
            await _dbContext.SaveChangesAsync();
            return Ok(job);
        }

        /// <summary>
        /// Deletes a job posting. Only admins may call this endpoint.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var job = await _dbContext.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            _dbContext.Jobs.Remove(job);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }

    /// <summary>
    /// DTO for creating/updating jobs.
    /// </summary>
    public class JobInput
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string>? RequiredSkills { get; set; }
        public List<string>? NiceToHaveSkills { get; set; }
    }
}