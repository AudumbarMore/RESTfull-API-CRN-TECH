using Microsoft.AspNetCore.Identity;

namespace ProductAPI.Domain.Entities;

/// <summary>
/// Application user extending ASP.NET Core Identity.
/// </summary>
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
