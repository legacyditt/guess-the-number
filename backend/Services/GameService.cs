using System.Collections.Concurrent;
using GuessNumberApi.Models;

namespace GuessNumberApi.Services;

// Pembungkus hasil tebakan agar Service terpisah dari urusan HTTP (404/400/200)
public record GuessResult(bool Found, bool IsValid, string? Error, GameResponse? Response);

// Logika inti game (menggantikan logika console sebelumnya)
public class GameService
{
    private const int DefaultMin = 1;
    private const int DefaultMax = 100;
    private const int DefaultMaxAttempts = 10;

    // Penyimpanan sesi di memori yang aman untuk banyak request bersamaan (thread-safe)
    private readonly ConcurrentDictionary<Guid, GameSession> _sessions = new();
     private readonly Func<int, int, int> _nextRandom;

    // Constructor default untuk production (DI)
    public GameService() : this(Random.Shared.Next) { }

    // Constructor untuk unit test agar angka acak bisa dikendalikan
    public GameService(Func<int, int, int> nextRandom)
    {
        _nextRandom = nextRandom;
    }
    // Memulai sesi game baru dan mengacak angka rahasia
    public GameResponse StartGame()
    {
        var session = new GameSession
        {
            SecretNumber = Random.Shared.Next(DefaultMin, DefaultMax + 1),
            AttemptsLeft = DefaultMaxAttempts,
            MaxAttempts = DefaultMaxAttempts,
            Min = DefaultMin,
            Max = DefaultMax,
            IsFinished = false
        };

        // Simpan sesi berdasarkan ID unik agar bisa dicari saat user menebak
        _sessions[session.Id] = session;

        return new GameResponse(
            GameId: session.Id,
            Status: "playing",
            Message: $"Pilih angka antara {session.Min} - {session.Max}",
            AttemptsLeft: session.AttemptsLeft,
            Min: session.Min,
            Max: session.Max
        );
    }

    // Memproses 1 kali tebakan user untuk sesi tertentu
    public GuessResult MakeGuess(Guid gameId, int guess)
    {
        // Cek apakah sesi dengan ID tersebut ada
        if (!_sessions.TryGetValue(gameId, out var session))
        {
            return new GuessResult(Found: false, IsValid: false, Error: "Sesi game tidak ditemukan.", Response: null);
        }

        // Kunci sesi sementara agar 2 request bersamaan tidak merusak hitungan AttemptsLeft
        lock (session)
        {
            // Tolak jika game sudah menang atau kalah
            if (session.IsFinished)
            {
                return new GuessResult(Found: true, IsValid: false, Error: "Game sudah selesai. Silakan mulai game baru.", Response: null);
            }

            // Validasi rentang angka tanpa mengurangi sisa kesempatan
            if (guess < session.Min || guess > session.Max)
            {
                return new GuessResult(Found: true, IsValid: false, Error: $"Angka harus antara {session.Min} dan {session.Max}.", Response: null);
            }

            // Kondisi menang: angka tebakan cocok
            if (guess == session.SecretNumber)
            {
                int usedAttempts = session.MaxAttempts - session.AttemptsLeft + 1;
                session.IsFinished = true;

                return new GuessResult(
                    Found: true,
                    IsValid: true,
                    Error: null,
                    Response: new GameResponse(
                        GameId: session.Id,
                        Status: "won",
                        Message: $"Tebakan anda benar! ({usedAttempts} kali percobaan)",
                        AttemptsLeft: session.AttemptsLeft,
                        Min: session.Min,
                        Max: session.Max,
                        UsedAttempts: usedAttempts,
                        SecretNumber: session.SecretNumber
                    )
                );
            }

            // Tebakan valid tapi salah -> kurangi kesempatan
            session.AttemptsLeft--;

            // Kondisi kalah: kesempatan habis
            if (session.AttemptsLeft == 0)
            {
                session.IsFinished = true;
                return new GuessResult(
                    Found: true,
                    IsValid: true,
                    Error: null,
                    Response: new GameResponse(
                        GameId: session.Id,
                        Status: "lost",
                        Message: $"Game Over! Angka yang benar: {session.SecretNumber}",
                        AttemptsLeft: 0,
                        Min: session.Min,
                        Max: session.Max,
                        SecretNumber: session.SecretNumber
                    )
                );
            }

            // Masih ada kesempatan -> beri petunjuk terlalu rendah / tinggi
            string hint = guess < session.SecretNumber
                ? $"{guess} terlalu rendah."
                : $"{guess} terlalu tinggi.";

            return new GuessResult(
                Found: true,
                IsValid: true,
                Error: null,
                Response: new GameResponse(
                    GameId: session.Id,
                    Status: "playing",
                    Message: hint,
                    AttemptsLeft: session.AttemptsLeft,
                    Min: session.Min,
                    Max: session.Max
                )
            );
        }
    }
}