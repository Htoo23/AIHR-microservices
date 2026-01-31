using Microsoft.Extensions.Configuration;

namespace JobService.Services
{
    /// <summary>
    /// Basic skill extractor for job descriptions. Uses a configured list of known skills and alias mappings.
    /// </summary>
    public class SkillExtractor : ISkillExtractor
    {
        private readonly HashSet<string> _knownSkills;
        private readonly Dictionary<string, string> _aliasMap;

        public SkillExtractor(IConfiguration configuration)
        {
            var skillsConfig = configuration["KnownSkills:List"] ?? configuration["KnownSkills__List"] ?? string.Empty;
            _knownSkills = new HashSet<string>(skillsConfig.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToLowerInvariant()));
            if (_knownSkills.Count == 0)
            {
                _knownSkills = new HashSet<string>(new[] { "python", "java", "c#", "nodejs", "javascript", "go", "php", "ruby" });
            }
            _aliasMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "python3", "python" },
                { "python2", "python" },
                { "node.js", "nodejs" },
                { "node js", "nodejs" },
                { "node", "nodejs" },
                { "csharp", "c#" },
                { "c sharp", "c#" },
                { "js", "javascript" }
            };
        }

        public List<string> ExtractSkills(string text)
        {
            var found = new HashSet<string>(_knownSkills.Comparer);
            var lower = text.ToLowerInvariant();
            foreach (var alias in _aliasMap.Keys)
            {
                if (lower.Contains(alias.ToLowerInvariant()))
                {
                    found.Add(_aliasMap[alias]);
                }
            }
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