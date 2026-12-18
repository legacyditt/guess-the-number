using GuessNumberApi.Common;
using GuessNumberApi.Data;
using GuessNumberApi.DTOs;
using GuessNumberApi.Models;
using GuessNumberApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Services;

/// <summary>
/// Implements player registration and login against PostgreSQL using ASP.NET Core password hashing.
/// </summary>
public class AuthService(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim().ToLowerInvariant();

        var exists = await context.Users.AnyAsync(u => u.Username == normalizedUsername);
        if (exists)
        {
            throw new AppException("Username sudah digunakan.", StatusCodes.Status409Conflict);
        }

        var user = new User
        {
            Username = normalizedUsername,
            Role = AppRoles.Player
        };
        user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var (token, expiresAt) = jwtTokenService.GenerateToken(user);
        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim().ToLowerInvariant();

        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == normalizedUsername);
        if (user is null)
        {
            throw new AppException("Username atau password salah.", StatusCodes.Status401Unauthorized);
        }

        var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            throw new AppException("Username atau password salah.", StatusCodes.Status401Unauthorized);
        }

        var (token, expiresAt) = jwtTokenService.GenerateToken(user);
        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }
}