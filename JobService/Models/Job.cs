namespace JobService.Models
{
    /// <summary>
    /// Represents a job posting with required and optional skills extracted from the description.
    /// </summary>
    public class Job
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        /// <summary>
        /// Comma-separated list of required skill identifiers.
        /// </summary>
        public string RequiredSkills { get; set; } = string.Empty;
        /// <summary>
        /// Comma-separated list of optional skill identifiers.
        /// </summary>
        public string NiceToHaveSkills { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}