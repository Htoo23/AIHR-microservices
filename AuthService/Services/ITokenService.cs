using AuthService.Models;

namespace AuthService.Services
{
    /// <summary>
    /// Defines an abstraction for generating JWT access and refresh tokens.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a pair of access and refresh tokens for a given user.
        /// </summary>
        /// <param name="user">The user for whom to generate tokens.</param>
        /// <returns>A tuple containing an access token and refresh token.</returns>
        Task<(string AccessToken, string RefreshToken)> GenerateTokensAsync(User user);
    }
}