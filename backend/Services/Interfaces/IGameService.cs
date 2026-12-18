using GuessNumberApi.DTOs;

namespace GuessNumberApi.Services.Interfaces;

/// <summary>
/// Manages guess-the-number game sessions and leaderboard queries.
/// </summary>
public interface IGameService
{
    Task<GameDto> StartGameAsync(Guid userId);
    Task<GameDto> MakeGuessAsync(Guid gameId, Guid userId, int guess);
    Task<IReadOnlyList<LeaderboardEntryDto>> GetLeaderboardAsync(int limit = 10);
}