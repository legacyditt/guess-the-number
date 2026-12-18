using GuessNumberApi.Common;
using GuessNumberApi.Data;
using GuessNumberApi.DTOs;
using GuessNumberApi.Models;
using GuessNumberApi.Services;
using GuessNumberApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Tests;

/// <summary>
/// Unit tests for <see cref="AuthService"/> covering registration, duplicate checks, and login verification.
/// </summary>
public class AuthServiceTests
{
    // Lightweight stub avoids needing IConfiguration/Jwt:Key just to test AuthService logic.
    private sealed class FakeJwtTokenService : IJwtTokenService
    {
        public (string Token, DateTime ExpiresAt) GenerateToken(User user) =>
            ($"fake-jwt-for-{user.Username}", DateTime.UtcNow.AddHours(1));
    }

    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static AuthService CreateService(AppDbContext db) =>
        new(db, new PasswordHasher<User>(), new FakeJwtTokenService());

    [Fact]
    public async Task RegisterAsync_CreatesNormalizedUserAndReturnsToken()
    {
        await using var db = CreateInMemoryDb();
        var service = CreateService(db);

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Username = "  Budi  ",
            Password = "Password123"
        });

        Assert.Equal("budi", result.Username);
        Assert.Equal(AppRoles.Player, result.Role);
        Assert.Equal("fake-jwt-for-budi", result.Token);

        var savedUser = await db.Users.SingleAsync();
        Assert.Equal("budi", savedUser.Username);
        Assert.NotEqual("Password123", savedUser.PasswordHash);
    }

    [Fact]
    public async Task RegisterAsync_WhenUsernameAlreadyExists_ThrowsConflict()
    {
        await using var db = CreateInMemoryDb();
        var service = CreateService(db);

        await service.RegisterAsync(new RegisterRequestDto
        {
            Username = "andi",
            Password = "Password123"
        });

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.RegisterAsync(new RegisterRequestDto
            {
                Username = "ANDI",
                Password = "OtherPassword123"
            }));

        Assert.Equal(StatusCodes.Status409Conflict, ex.StatusCode);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        await using var db = CreateInMemoryDb();
        var service = CreateService(db);

        await service.RegisterAsync(new RegisterRequestDto
        {
            Username = "sari",
            Password = "Password123"
        });

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Username = "Sari",
            Password = "Password123"
        });

        Assert.Equal("sari", result.Username);
        Assert.Equal("fake-jwt-for-sari", result.Token);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ThrowsUnauthorized()
    {
        await using var db = CreateInMemoryDb();
        var service = CreateService(db);

        await service.RegisterAsync(new RegisterRequestDto
        {
            Username = "sari",
            Password = "Password123"
        });

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.LoginAsync(new LoginRequestDto
            {
                Username = "sari",
                Password = "SalahPassword"
            }));

        Assert.Equal(StatusCodes.Status401Unauthorized, ex.StatusCode);
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ThrowsUnauthorized()
    {
        await using var db = CreateInMemoryDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.LoginAsync(new LoginRequestDto
            {
                Username = "tidak_ada",
                Password = "Password123"
            }));

        Assert.Equal(StatusCodes.Status401Unauthorized, ex.StatusCode);
    }
}