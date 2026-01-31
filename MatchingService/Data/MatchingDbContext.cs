using MatchingService.Models;
using Microsoft.EntityFrameworkCore;

namespace MatchingService.Data
{
    /// <summary>
    /// DbContext for persisting match results and audit trails.
    /// </summary>
    public class MatchingDbContext : DbContext
    {
        public MatchingDbContext(DbContextOptions<MatchingDbContext> options) : base(options)
        {
        }

        public DbSet<MatchResult> MatchResults => Set<MatchResult>();
    }
}