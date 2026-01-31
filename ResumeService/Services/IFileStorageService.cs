using Microsoft.AspNetCore.Http;

namespace ResumeService.Services
{
    /// <summary>
    /// Defines operations for storing uploaded resume files and computing content hashes.
    /// </summary>
    public interface IFileStorageService
    {
        /// <summary>
        /// Saves an uploaded file to disk and returns the file path and its hash.
        /// </summary>
        /// <param name="file">The uploaded file to save.</param>
        /// <returns>A tuple containing the absolute file path and the computed hash.</returns>
        Task<(string FilePath, string FileHash)> SaveFileAsync(IFormFile file);
    }
}