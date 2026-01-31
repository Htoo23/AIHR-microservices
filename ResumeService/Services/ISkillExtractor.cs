namespace ResumeService.Services
{
    /// <summary>
    /// Defines operations for extracting and normalizing skills from raw resume text.
    /// </summary>
    public interface ISkillExtractor
    {
        /// <summary>
        /// Extracts skills from free-form text and returns a normalized, deduplicated list.
        /// </summary>
        /// <param name="text">The text from which to extract skills.</param>
        /// <returns>A list of normalized skill identifiers.</returns>
        List<string> ExtractSkills(string text);
    }
}