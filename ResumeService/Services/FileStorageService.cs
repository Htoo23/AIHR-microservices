using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace ResumeService.Services
{
    /// <summary>
    /// Simple implementation of IFileStorageService that writes files to the local filesystem
    /// and computes a SHA256 hash of the file contents to detect duplicates.
    /// </summary>
    public class FileStorageService : IFileStorageService
    {
        private readonly string _storagePath;

        public FileStorageService(IConfiguration configuration)
        {
            // Determine storage path from configuration, defaulting to "storage" directory in working dir
            _storagePath = configuration["Storage:Path"] ?? configuration["Storage__Path"] ?? "storage";
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        /// <inheritdoc />
        public async Task<(string FilePath, string FileHash)> SaveFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty");
            }
            // Compute hash while reading into memory
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var bytes = ms.ToArray();
            using var sha = SHA256.Create();
            var hashBytes = sha.ComputeHash(bytes);
            var hash = BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLowerInvariant();

            // Save file
            var extension = Path.GetExtension(file.FileName);
            var newFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(_storagePath, newFileName);
            await File.WriteAllBytesAsync(fullPath, bytes);
            return (fullPath, hash);
        }
    }
}