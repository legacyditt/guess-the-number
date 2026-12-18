using GuessNumberApi.Common;
using GuessNumberApi.Data;
using GuessNumberApi.DTOs;
using GuessNumberApi.Models;
using GuessNumberApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Services;

/// <summary>
/// Implements guess-the-number game rules backed by PostgreSQL via EF Core.
/// </summary>
public class GameService(AppDbContext context) : IGameService
{
    private const int DefaultMin = 1;
    private const int DefaultMax = 100;
    private const int DefaultMaxAttempts = 10;

    public async Task<GameDto> StartGameAsync(Guid userId)
    {
        var session = new GameSession
        {
            UserId = userId,
            SecretNumber = Random.Shared.Next(DefaultMin, DefaultMax + 1),
            AttemptsLeft = DefaultMaxAttempts,
            MaxAttempts = DefaultMaxAttempts,
            Min = DefaultMin,
            Max = DefaultMax,
            Status = "playing",
            IsFinished = false
        };

        context.GameSessions.Add(session);
        await context.SaveChangesAsync();

        return MapToDto(session, $"Pilih angka antara {session.Min} - {session.Max}");
    }

    public async Task<GameDto> MakeGuessAsync(Guid gameId, Guid userId, int guess)
    {
        var session = await context.GameSessions.FindAsync(gameId)
            ?? throw new AppException("Sesi game tidak ditemukan.", StatusCodes.Status404NotFound);

        // Prevent other authenticated players from guessing inside someone else's session.
        if (session.UserId != userId)
        {
            throw new AppException("Anda tidak memiliki akses ke sesi game ini.", StatusCodes.Status403Forbidden);
        }

        if (session.IsFinished)
        {
            throw new AppException("Game sudah selesai. Silakan mulai game baru.", StatusCodes.Status400BadRequest);
        }

        if (guess < session.Min || guess > session.Max)
        {
            throw new AppException($"Angka harus antara {session.Min} dan {session.Max}.", StatusCodes.Status400BadRequest);
        }

        if (guess == session.SecretNumber)
        {
            var usedAttempts = session.MaxAttempts - session.AttemptsLeft + 1;
            session.Status = "won";
            session.IsFinished = true;
            session.UsedAttempts = usedAttempts;
            session.FinishedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();

            return MapToDto(session, $"Tebakan anda benar! ({usedAttempts} kali percobaan)");
        }

        session.AttemptsLeft--;

        if (session.AttemptsLeft == 0)
        {
            session.Status = "lost";
            session.IsFinished = true;
            session.FinishedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();

            return MapToDto(session, $"Game Over! Angka yang benar: {session.SecretNumber}");
        }

        await context.SaveChangesAsync();

        var hint = guess < session.SecretNumber
            ? $"{guess} terlalu rendah."
            : $"{guess} terlalu tinggi.";

        return MapToDto(session, hint);
    }

    public async Task<IReadOnlyList<LeaderboardEntryDto>> GetLeaderboardAsync(int limit = 10)
    {
        var safeLimit = Math.Clamp(limit, 1, 50);

        return await context.GameSessions
            .AsNoTracking()
            .Where(g => g.Status == "won" && g.UsedAttempts != null && g.FinishedAt != null)
            .OrderBy(g => g.UsedAttempts)
            .ThenBy(g => g.FinishedAt)
            .Take(safeLimit)
            .Select(g => new LeaderboardEntryDto
            {
                Username = g.User.Username,
                UsedAttempts = g.UsedAttempts!.Value,
                FinishedAt = g.FinishedAt!.Value
            })
            .ToListAsync();
    }

    private static GameDto MapToDto(GameSession session, string message) => new()
    {
        GameId = session.Id,
        Status = session.Status,
        Message = message,
        AttemptsLeft = session.AttemptsLeft,
        Min = session.Min,
        Max = session.Max,
        UsedAttempts = session.UsedAttempts,
        SecretNumber = session.IsFinished ? session.SecretNumber : null
    };
}