using GuessNumberApi.Common;
using GuessNumberApi.Data;
using GuessNumberApi.Models;
using GuessNumberApi.Services;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Tests;

/// <summary>
/// Unit tests for <see cref="GameService"/> covering gameplay rules, ownership checks, and leaderboard ordering.
/// </summary>
public class GameServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            // Unique database name per test prevents state leakage across parallel test runs.
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task StartGameAsync_CreatesPlayingSessionWithTenAttempts()
    {
        await using var db = CreateInMemoryDb();
        var service = new GameService(db);
        var userId = Guid.NewGuid();

        var result = await service.StartGameAsync(userId);

        Assert.Equal("playing", result.Status);
        Assert.Equal(10, result.AttemptsLeft);
        Assert.Null(result.SecretNumber);
        Assert.Equal(1, await db.GameSessions.CountAsync());
    }

    [Fact]
    public async Task MakeGuessAsync_WhenGuessMatchesSecret_SetsWonAndRevealsSecret()
    {
        await using var db = CreateInMemoryDb();
        var userId = Guid.NewGuid();
        var session = new GameSession
        {
            UserId = userId,
            SecretNumber = 42,
            AttemptsLeft = 10,
            MaxAttempts = 10,
            Min = 1,
            Max = 100
        };
        db.GameSessions.Add(session);
        await db.SaveChangesAsync();

        var service = new GameService(db);
        var result = await service.MakeGuessAsync(session.Id, userId, 42);

        Assert.Equal("won", result.Status);
        Assert.Equal(1, result.UsedAttempts);
        Assert.Equal(42, result.SecretNumber);
    }

    [Fact]
    public async Task MakeGuessAsync_WhenGuessIsWrong_DecrementsAttemptsAndReturnsHint()
    {
        await using var db = CreateInMemoryDb();
        var userId = Guid.NewGuid();
        var session = new GameSession
        {
            UserId = userId,
            SecretNumber = 70,
            AttemptsLeft = 10,
            MaxAttempts = 10,
            Min = 1,
            Max = 100
        };
        db.GameSessions.Add(session);
        await db.SaveChangesAsync();

        var service = new GameService(db);
        var result = await service.MakeGuessAsync(session.Id, userId, 30);

        Assert.Equal("playing", result.Status);
        Assert.Equal(9, result.AttemptsLeft);
        Assert.Contains("terlalu rendah", result.Message);
        Assert.Null(result.SecretNumber);
    }

    [Fact]
    public async Task MakeGuessAsync_WhenDifferentUserAccessesSession_ThrowsForbidden()
    {
        await using var db = CreateInMemoryDb();
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var session = new GameSession
        {
            UserId = ownerId,
            SecretNumber = 50,
            AttemptsLeft = 10,
            MaxAttempts = 10,
            Min = 1,
            Max = 100
        };
        db.GameSessions.Add(session);
        await db.SaveChangesAsync();

        var service = new GameService(db);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.MakeGuessAsync(session.Id, otherUserId, 50));

        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public async Task MakeGuessAsync_WhenOutOfRange_ThrowsBadRequestWithoutLosingAttempt()
    {
        await using var db = CreateInMemoryDb();
        var userId = Guid.NewGuid();
        var session = new GameSession
        {
            UserId = userId,
            SecretNumber = 50,
            AttemptsLeft = 10,
            MaxAttempts = 10,
            Min = 1,
            Max = 100
        };
        db.GameSessions.Add(session);
        await db.SaveChangesAsync();

        var service = new GameService(db);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.MakeGuessAsync(session.Id, userId, 150));

        Assert.Equal(400, ex.StatusCode);

        var updated = await db.GameSessions.FindAsync(session.Id);
        Assert.Equal(10, updated!.AttemptsLeft);
    }

    [Fact]
    public async Task GetLeaderboardAsync_ReturnsOnlyWonGamesOrderedByFewestAttempts()
    {
        await using var db = CreateInMemoryDb();
        var userA = new User { Username = "andi", PasswordHash = "hash" };
        var userB = new User { Username = "budi", PasswordHash = "hash" };
        db.Users.AddRange(userA, userB);

        db.GameSessions.AddRange(
            new GameSession
            {
                UserId = userA.Id,
                SecretNumber = 10,
                AttemptsLeft = 5,
                MaxAttempts = 10,
                Min = 1,
                Max = 100,
                Status = "won",
                IsFinished = true,
                UsedAttempts = 5,
                FinishedAt = DateTime.UtcNow.AddMinutes(-10)
            },
            new GameSession
            {
                UserId = userB.Id,
                SecretNumber = 20,
                AttemptsLeft = 8,
                MaxAttempts = 10,
                Min = 1,
                Max = 100,
                Status = "won",
                IsFinished = true,
                UsedAttempts = 2,
                FinishedAt = DateTime.UtcNow.AddMinutes(-5)
            },
            new GameSession
            {
                UserId = userA.Id,
                SecretNumber = 30,
                AttemptsLeft = 0,
                MaxAttempts = 10,
                Min = 1,
                Max = 100,
                Status = "lost",
                IsFinished = true,
                FinishedAt = DateTime.UtcNow
            }
        );
        await db.SaveChangesAsync();

        var service = new GameService(db);
        var leaderboard = await service.GetLeaderboardAsync();

        Assert.Equal(2, leaderboard.Count);
        Assert.Equal("budi", leaderboard[0].Username);
        Assert.Equal(2, leaderboard[0].UsedAttempts);
        Assert.Equal("andi", leaderboard[1].Username);
    }
}