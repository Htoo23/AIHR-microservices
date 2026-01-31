namespace AuthService.Models
{
    /// <summary>
    /// Entity representing a refresh token used for issuing new JWT access tokens.
    /// </summary>
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
    }
}