using AuthService.Data;
using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Controllers
{
    /// <summary>
    /// Provides endpoints for user registration, login, and token refresh.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;
        private readonly ApplicationDbContext _dbContext;

        public AuthController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ITokenService tokenService, ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Registers a new user with the specified role.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto input)
        {
            var userExists = await _userManager.FindByNameAsync(input.Email);
            if (userExists != null)
            {
                return BadRequest(new { message = "User already exists" });
            }

            var user = new User
            {
                Email = input.Email,
                UserName = input.Email
            };
            var result = await _userManager.CreateAsync(user, input.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            // Ensure role exists
            if (!await _roleManager.RoleExistsAsync(input.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(input.Role));
            }
            await _userManager.AddToRoleAsync(user, input.Role);

            // Generate tokens
            var tokens = await _tokenService.GenerateTokensAsync(user);
            var refreshToken = new RefreshToken
            {
                Token = tokens.RefreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };
            _dbContext.RefreshTokens.Add(refreshToken);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                access_token = tokens.AccessToken,
                refresh_token = tokens.RefreshToken
            });
        }

        /// <summary>
        /// Logs a user in and issues JWT access and refresh tokens.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto input)
        {
            var user = await _userManager.FindByNameAsync(input.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, input.Password))
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var tokens = await _tokenService.GenerateTokensAsync(user);
            var refreshToken = new RefreshToken
            {
                Token = tokens.RefreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };
            _dbContext.RefreshTokens.Add(refreshToken);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                access_token = tokens.AccessToken,
                refresh_token = tokens.RefreshToken
            });
        }

        /// <summary>
        /// Exchanges a refresh token for new access and refresh tokens.
        /// </summary>
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto input)
        {
            var stored = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == input.RefreshToken);
            if (stored == null || stored.ExpiryDate < DateTime.UtcNow)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token" });
            }
            var user = await _userManager.FindByIdAsync(stored.UserId);
            if (user == null)
            {
                return Unauthorized(new { message = "User not found" });
            }
            // Remove old token (token rotation)
            _dbContext.RefreshTokens.Remove(stored);
            await _dbContext.SaveChangesAsync();

            var tokens = await _tokenService.GenerateTokensAsync(user);
            var newRefresh = new RefreshToken
            {
                Token = tokens.RefreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };
            _dbContext.RefreshTokens.Add(newRefresh);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                access_token = tokens.AccessToken,
                refresh_token = tokens.RefreshToken
            });
        }
    }

    /// <summary>
    /// DTO for user registration.
    /// </summary>
    public class RegisterDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        /// <summary>
        /// Role assigned to the user. Allowed values: Recruiter, Admin.
        /// </summary>
        public string Role { get; set; } = "Recruiter";
    }

    /// <summary>
    /// DTO for user login.
    /// </summary>
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for requesting a token refresh.
    /// </summary>
    public class RefreshDto
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}