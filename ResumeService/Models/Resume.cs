namespace ResumeService.Models
{
    /// <summary>
    /// Represents a resume uploaded by a user and tracked through parsing and skill extraction stages.
    /// </summary>
    public class Resume
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the user who uploaded the resume. This is linked to AuthService's user Id.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Location on disk where the uploaded file is stored.
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Hash of the file contents used to detect duplicates.
        /// </summary>
        public string FileHash { get; set; } = string.Empty;

        /// <summary>
        /// Current processing status of the resume.
        /// </summary>
        public ResumeStatus Status { get; set; } = ResumeStatus.Pending;

        /// <summary>
        /// Extracted raw text from the resume.
        /// </summary>
        public string ParsedText { get; set; } = string.Empty;

        /// <summary>
        /// Comma-separated list of normalized skills extracted from the resume.
        /// </summary>
        public string ExtractedSkills { get; set; } = string.Empty;

        /// <summary>
        /// When the resume was uploaded.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}