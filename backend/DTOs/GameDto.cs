namespace GuessNumberApi.DTOs;

/// <summary>
/// Request payload for submitting a single number guess.
/// </summary>
public class GuessRequestDto
{
    public int Guess { get; set; }
}

/// <summary>
/// Public game state returned to the player after starting or making a guess.
/// </summary>
public class GameDto
{
    public Guid GameId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int AttemptsLeft { get; set; }
    public int Min { get; set; }
    public int Max { get; set; }
    public int? UsedAttempts { get; set; }

    /// <summary>
    /// Revealed only after the game finishes (won or lost) to prevent cheating.
    /// </summary>
    public int? SecretNumber { get; set; }
}

/// <summary>
/// Single row in the public leaderboard representing a completed winning game.
/// </summary>
public class LeaderboardEntryDto
{
    public string Username { get; set; } = string.Empty;
    public int UsedAttempts { get; set; }
    public DateTime FinishedAt { get; set; }
}