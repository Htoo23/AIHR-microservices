namespace JobService.Services
{
    /// <summary>
    /// Defines methods for extracting skill identifiers from text.
    /// </summary>
    public interface ISkillExtractor
    {
        List<string> ExtractSkills(string text);
    }
}