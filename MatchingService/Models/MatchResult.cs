namespace MatchingService.Models
{
    /// <summary>
    /// Represents a stored match result between a resume and a job posting.
    /// Includes the computed score and details of which skills matched or were missing.
    /// </summary>
    public class MatchResult
    {
        public Guid Id { get; set; }
        public Guid ResumeId { get; set; }
        public Guid JobId { get; set; }
        public double Score { get; set; }
        /// <summary>
        /// Comma-separated list of skills that matched the job requirements.
        /// </summary>
        public string MatchedSkills { get; set; } = string.Empty;
        /// <summary>
        /// Comma-separated list of required skills that were missing from the resume.
        /// </summary>
        public string MissingSkills { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}