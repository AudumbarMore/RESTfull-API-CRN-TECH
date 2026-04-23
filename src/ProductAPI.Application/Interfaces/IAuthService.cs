using ProductAPI.Application.DTOs;

namespace ProductAPI.Application.Interfaces;

/// <summary>Service contract for JWT authentication.</summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse> RefreshTokenAsync(TokenRequest request, CancellationToken ct = default);
    Task RevokeTokenAsync(string email, CancellationToken ct = default);
}
