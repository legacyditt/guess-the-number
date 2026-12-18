using System.ComponentModel.DataAnnotations;

namespace GuessNumberApi.Models;

/// <summary>
/// Represents a single guess-the-number game session persisted in PostgreSQL.
/// </summary>
public class GameSession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public int SecretNumber { get; set; }
    public int AttemptsLeft { get; set; }
    public int MaxAttempts { get; set; }
    public int Min { get; set; }
    public int Max { get; set; }

    /// <summary>
    /// Current session state: "playing", "won", or "lost".
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "playing";

    public bool IsFinished { get; set; }
    public int? UsedAttempts { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
}

// Temporary records kept until Step 5/6 migrates GameService and GameEndpoints to DTOs.
public record GuessRequest(int Guess);

public record GameResponse(
    Guid GameId,
    string Status,
    string Message,
    int AttemptsLeft,
    int Min,
    int Max,
    int? UsedAttempts = null,
    int? SecretNumber = null
);