namespace ProductAPI.Application.DTOs;

public record RegisterRequest(string FullName, string Email, string Password, string Role = "User");

public record LoginRequest(string Email, string Password);

public record TokenRequest(string AccessToken, string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiry,
    string Email,
    string FullName,
    IList<string> Roles
);
