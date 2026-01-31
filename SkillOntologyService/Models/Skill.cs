namespace SkillOntologyService.Models;

/// <summary>
/// Represents a canonical skill with optional synonyms.
/// This model is persisted to the ontology database.
/// </summary>
public class Skill
{
    public int Id { get; set; }
    /// <summary>
    /// The canonical name of the skill (e.g. "C#", "JavaScript").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// A list of synonyms or aliases for this skill.
    /// Synonyms are stored as a comma‑separated list for simplicity.
    /// In a production system this would be a separate table.
    /// </summary>
    public string Synonyms { get; set; } = string.Empty;

    /// <summary>
    /// Returns an array of synonyms split by comma.
    /// </summary>
    public IEnumerable<string> GetSynonymList()
    {
        return Synonyms?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  ?? Enumerable.Empty<string>();
    }
}