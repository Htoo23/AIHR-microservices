using JobService.Models;
using Microsoft.EntityFrameworkCore;

namespace JobService.Data
{
    /// <summary>
    /// DbContext for job postings.
    /// </summary>
    public class JobDbContext : DbContext
    {
        public JobDbContext(DbContextOptions<JobDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs => Set<Job>();
    }
}