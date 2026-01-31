using Microsoft.EntityFrameworkCore;
using ResumeService.Models;

namespace ResumeService.Data
{
    /// <summary>
    /// DbContext used by ResumeService to persist uploaded resumes and their processing state.
    /// </summary>
    public class ResumeDbContext : DbContext
    {
        public ResumeDbContext(DbContextOptions<ResumeDbContext> options) : base(options)
        {
        }

        public DbSet<Resume> Resumes => Set<Resume>();
    }
}