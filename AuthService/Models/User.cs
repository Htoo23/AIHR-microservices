using Microsoft.AspNetCore.Identity;

namespace AuthService.Models
{
    /// <summary>
    /// Extends the built-in IdentityUser to allow for additional properties in the future.
    /// </summary>
    public class User : IdentityUser
    {
        // Additional fields (e.g. FirstName, LastName) can be added here.
    }
}