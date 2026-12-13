namespace GuessNumberApi.Models;

// Data sesi 1 pemain yang disimpan di server
public class GameSession
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int SecretNumber { get; init; }
    public int AttemptsLeft { get; set; }
    public int MaxAttempts { get; init; }
    public int Min { get; init; }
    public int Max { get; init; }
    public bool IsFinished { get; set; }
}

// Data JSON yang dikirim frontend saat menebak
public record GuessRequest(int Guess);

// Data JSON yang dibalas backend ke frontend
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