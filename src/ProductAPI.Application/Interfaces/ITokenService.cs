using ProductAPI.Domain.Entities;

namespace ProductAPI.Application.Interfaces;

/// <summary>Contract for JWT token generation and validation.</summary>
public interface ITokenService
{
    string GenerateAccessToken(AppUser user, IList<string> roles);
    string GenerateRefreshToken();
    System.Security.Claims.ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
