using Microsoft.EntityFrameworkCore;
using SkillOntologyService.Models;

namespace SkillOntologyService.Data;

/// <summary>
/// DB context for the central skill ontology. For simplicity this uses a single table to store skills
/// and their comma separated synonyms. In a real implementation, synonyms would be modelled with
/// a separate join table.
/// </summary>
public class SkillOntologyDbContext : DbContext
{
    public SkillOntologyDbContext(DbContextOptions<SkillOntologyDbContext> options) : base(options)
    {
    }

    public DbSet<Skill> Skills => Set<Skill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Skill>().HasIndex(s => s.Name).IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}