using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;

namespace ResumeService.Services
{
    /// <summary>
    /// Basic skill extractor that looks for known skill keywords and their aliases within text.
    /// </summary>
    public class SkillExtractor : ISkillExtractor
    {
        private readonly HashSet<string> _knownSkills;
        private readonly Dictionary<string, string> _aliasMap;

        public SkillExtractor(IConfiguration configuration)
        {
            // Known skills can be provided via configuration (comma-separated) or fall back to a default set.
            var skillsConfig = configuration["KnownSkills:List"] ?? configuration["KnownSkills__List"] ?? string.Empty;
            _knownSkills = new HashSet<string>(skillsConfig
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLowerInvariant()));
            if (_knownSkills.Count == 0)
            {
                _knownSkills = new HashSet<string>(new[] { "python", "java", "c#", "nodejs", "javascript", "go", "php", "ruby" });
            }

            // Define aliases to normalize different spellings or versions of the same skill.
            _aliasMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "python3", "python" },
                { "python2", "python" },
                { "python 3", "python" },
                { "python 2", "python" },
                { "node.js", "nodejs" },
                { "node js", "nodejs" },
                { "node", "nodejs" },
                { "csharp", "c#" },
                { "c sharp", "c#" },
                { "js", "javascript" }
            };
        }

        /// <inheritdoc />
        public List<string> ExtractSkills(string text)
        {
            var found = new HashSet<string>(_knownSkills.Comparer);
            var lower = text.ToLowerInvariant();

            // Look for aliases first
            foreach (var alias in _aliasMap.Keys)
            {
                if (lower.Contains(alias.ToLowerInvariant()))
                {
                    var normalized = _aliasMap[alias];
                    found.Add(normalized);
                }
            }

            // Then look for known skills explicitly
            foreach (var skill in _knownSkills)
            {
                if (lower.Contains(skill.ToLowerInvariant()))
                {
                    found.Add(skill);
                }
            }

            return found.ToList();
        }
    }
}