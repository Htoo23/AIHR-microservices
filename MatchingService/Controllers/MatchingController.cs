using MatchingService.Data;
using MatchingService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MatchingService.Controllers
{
    /// <summary>
    /// Provides endpoints for computing resume-job matches, retrieving history, ranking candidates, and analytics.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MatchingController : ControllerBase
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly MatchingDbContext _dbContext;

        public MatchingController(IHttpClientFactory clientFactory, MatchingDbContext dbContext)
        {
            _clientFactory = clientFactory;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Computes the match score for a given resume and job posting. Stores the result for auditing.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "RecruiterOnly")]
        public async Task<IActionResult> Match([FromBody] MatchRequestDto request)
        {
            // Retrieve resume details from ResumeService
            var resumeClient = _clientFactory.CreateClient("ResumeService");
            var jobClient = _clientFactory.CreateClient("JobService");

            // Forward the bearer token to downstream services if present
            var authHeader = HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader))
            {
                resumeClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authHeader.Split(' ').Last());
                jobClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authHeader.Split(' ').Last());
            }

            // Fetch resume info
            HttpResponseMessage resumeResp;
            try
            {
                resumeResp = await resumeClient.GetAsync($"api/resumes/{request.ResumeId}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to contact ResumeService", detail = ex.Message });
            }
            if (!resumeResp.IsSuccessStatusCode)
            {
                return StatusCode((int)resumeResp.StatusCode, new { message = "Error fetching resume", status = resumeResp.StatusCode });
            }
            var resumeJson = await resumeResp.Content.ReadAsStringAsync();
            var resume = JsonSerializer.Deserialize<ResumeDto>(resumeJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (resume == null)
            {
                return BadRequest(new { message = "Could not parse resume response" });
            }
            if (!string.Equals(resume.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Resume is not yet processed. Please wait until parsing is completed." });
            }
            var resumeSkills = resume.ExtractedSkills?.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim().ToLowerInvariant()).ToList() ?? new List<string>();

            // Fetch job info
            HttpResponseMessage jobResp;
            try
            {
                jobResp = await jobClient.GetAsync($"api/jobs/{request.JobId}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to contact JobService", detail = ex.Message });
            }
            if (!jobResp.IsSuccessStatusCode)
            {
                return StatusCode((int)jobResp.StatusCode, new { message = "Error fetching job", status = jobResp.StatusCode });
            }
            var jobJson = await jobResp.Content.ReadAsStringAsync();
            var job = JsonSerializer.Deserialize<JobDto>(jobJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (job == null)
            {
                return BadRequest(new { message = "Could not parse job response" });
            }
            var requiredSkills = job.RequiredSkills?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToLowerInvariant()).ToList() ?? new List<string>();
            var niceSkills = job.NiceToHaveSkills?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToLowerInvariant()).ToList() ?? new List<string>();

            // Compute overlaps
            var matchedRequired = requiredSkills.Intersect(resumeSkills).ToList();
            var matchedNice = niceSkills.Intersect(resumeSkills).ToList();
            var missingRequired = requiredSkills.Except(resumeSkills).ToList();
            double reqWeight = 1.0;
            double niceWeight = 0.5;
            double totalPossible = requiredSkills.Count * reqWeight + niceSkills.Count * niceWeight;
            double actual = matchedRequired.Count * reqWeight + matchedNice.Count * niceWeight;
            double score = totalPossible > 0 ? (actual / totalPossible) * 100.0 : 0.0;

            var matchResult = new MatchResult
            {
                Id = Guid.NewGuid(),
                ResumeId = request.ResumeId,
                JobId = request.JobId,
                Score = Math.Round(score, 2),
                MatchedSkills = string.Join(',', matchedRequired.Union(matchedNice)),
                MissingSkills = string.Join(',', missingRequired),
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.MatchResults.Add(matchResult);
            await _dbContext.SaveChangesAsync();

            return Ok(new MatchResponseDto
            {
                Score = matchResult.Score,
                MatchedSkills = matchedRequired.Union(matchedNice).ToList(),
                MissingSkills = missingRequired,
                ResumeId = request.ResumeId,
                JobId = request.JobId
            });
        }

        /// <summary>
        /// Returns a paginated history of match results.
        /// </summary>
        [HttpGet("history")]
        [Authorize]
        public async Task<IActionResult> History(int page = 1, int pageSize = 20)
        {
            var matches = await _dbContext.MatchResults
                .OrderByDescending(m => m.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return Ok(matches);
        }

        /// <summary>
        /// Ranks all resumes for a specific job by their match scores.
        /// </summary>
        [HttpGet("job/{jobId}/rank")]
        [Authorize]
        public async Task<IActionResult> Rank(Guid jobId, int page = 1, int pageSize = 20)
        {
            var results = await _dbContext.MatchResults
                .Where(m => m.JobId == jobId)
                .OrderByDescending(m => m.Score)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return Ok(results);
        }

        /// <summary>
        /// Returns analytics including total processed resumes, average match score, and top missing skills.
        /// Only admins may call this endpoint.
        /// </summary>
        [HttpGet("admin/metrics")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Metrics()
        {
            var totalMatches = await _dbContext.MatchResults.CountAsync();
            var avgScore = totalMatches > 0 ? await _dbContext.MatchResults.AverageAsync(m => m.Score) : 0.0;
            // Compute top missing skills
            var missingCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var allMissing = await _dbContext.MatchResults.Select(m => m.MissingSkills).ToListAsync();
            foreach (var entry in allMissing)
            {
                if (string.IsNullOrWhiteSpace(entry)) continue;
                foreach (var skill in entry.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var key = skill.Trim().ToLowerInvariant();
                    if (missingCounts.ContainsKey(key)) missingCounts[key]++;
                    else missingCounts[key] = 1;
                }
            }
            var topMissing = missingCounts.OrderByDescending(kv => kv.Value).Take(10).Select(kv => new { Skill = kv.Key, Count = kv.Value });
            return Ok(new
            {
                total_matches = totalMatches,
                average_score = Math.Round(avgScore, 2),
                top_missing_skills = topMissing
            });
        }
    }

    /// <summary>
    /// Request DTO to compute match.
    /// </summary>
    public class MatchRequestDto
    {
        public Guid ResumeId { get; set; }
        public Guid JobId { get; set; }
    }

    /// <summary>
    /// Response DTO for match results.
    /// </summary>
    public class MatchResponseDto
    {
        public Guid ResumeId { get; set; }
        public Guid JobId { get; set; }
        public double Score { get; set; }
        public List<string> MatchedSkills { get; set; } = new();
        public List<string> MissingSkills { get; set; } = new();
    }

    /// <summary>
    /// DTO used to deserialize a resume from ResumeService.
    /// </summary>
    public class ResumeDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ParsedText { get; set; } = string.Empty;
        public List<string>? ExtractedSkills { get; set; }
    }

    /// <summary>
    /// DTO used to deserialize a job from JobService.
    /// </summary>
    public class JobDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? RequiredSkills { get; set; }
        public string? NiceToHaveSkills { get; set; }
    }
}