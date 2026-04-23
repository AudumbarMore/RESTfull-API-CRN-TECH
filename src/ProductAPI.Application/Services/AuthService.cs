using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entities;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<AppUser> userManager,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _userManager  = userManager;
        _tokenService = tokenService;
        _logger       = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Registering user {Email}", request.Email);

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new DomainValidationException($"Email '{request.Email}' is already registered.");

        var user = new AppUser
        {
            FullName = request.FullName,
            Email    = request.Email,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new DomainValidationException(errors);
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        return await BuildAuthResponseAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Login attempt for {Email}", request.Email);

        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new NotFoundException("User", request.Email);

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
            throw new DomainValidationException("Invalid credentials.");

        return await BuildAuthResponseAsync(user);
    }

    public async Task<AuthResponse> RefreshTokenAsync(TokenRequest request, CancellationToken ct = default)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken)
            ?? throw new DomainValidationException("Invalid access token.");

        var email = principal.Identity?.Name
            ?? throw new DomainValidationException("Invalid token claims.");

        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("User", email);

        if (user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new DomainValidationException("Invalid or expired refresh token.");

        return await BuildAuthResponseAsync(user);
    }

    public async Task RevokeTokenAsync(string email, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("User", email);

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);
    }

    // ── Private helpers ──────────────────────────────────────────────────────
    private async Task<AuthResponse> BuildAuthResponseAsync(AppUser user)
    {
        var roles        = await _userManager.GetRolesAsync(user);
        var accessToken  = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var expiry       = DateTime.UtcNow.AddMinutes(60);

        user.RefreshToken           = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return new AuthResponse(accessToken, refreshToken, expiry, user.Email!, user.FullName, roles);
    }
}
