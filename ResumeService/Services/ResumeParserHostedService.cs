using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ResumeService.Data;
using ResumeService.Models;

namespace ResumeService.Services
{
    /// <summary>
    /// Background service that scans for newly uploaded resumes, extracts text and skills,
    /// and updates their status accordingly. It runs periodically until the application shuts down.
    /// </summary>
    public class ResumeParserHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ResumeParserHostedService> _logger;

        public ResumeParserHostedService(IServiceScopeFactory scopeFactory, ILogger<ResumeParserHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ResumeDbContext>();
                    var extractor = scope.ServiceProvider.GetRequiredService<ISkillExtractor>();
                    // Fetch all pending resumes
                    var pending = await db.Resumes.Where(r => r.Status == ResumeStatus.Pending).ToListAsync(stoppingToken);
                    foreach (var resume in pending)
                    {
                        resume.Status = ResumeStatus.Processing;
                        await db.SaveChangesAsync(stoppingToken);
                        try
                        {
                            var text = await ExtractTextAsync(resume.FilePath);
                            resume.ParsedText = text;
                            var skills = extractor.ExtractSkills(text);
                            resume.ExtractedSkills = string.Join(',', skills);
                            resume.Status = ResumeStatus.Completed;
                            _logger.LogInformation($"Processed resume {resume.Id}: extracted {skills.Count} skills.");
                        }
                        catch (Exception ex)
                        {
                            resume.Status = ResumeStatus.Failed;
                            resume.ParsedText = string.Empty;
                            _logger.LogError(ex, $"Failed to parse resume {resume.Id}");
                        }
                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in resume parser background service");
                }
                // Sleep for a period before scanning again
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        /// <summary>
        /// Very simple file text extraction that only returns placeholder text for binary formats.
        /// In a production system, you would integrate with a proper PDF/DOCX parsing library.
        /// </summary>
        private async Task<string> ExtractTextAsync(string path)
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            switch (extension)
            {
                case ".txt":
                    return await File.ReadAllTextAsync(path);
                case ".pdf":
                case ".docx":
                case ".doc":
                    // Placeholder: in practice, use a library like PdfPig or OpenXml to extract text
                    return $"[binary file {Path.GetFileName(path)}]";
                default:
                    return $"[unknown file {Path.GetFileName(path)}]";
            }
        }
    }
}