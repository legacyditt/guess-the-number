using GuessNumberApi.Models;
using GuessNumberApi.Services;

namespace GuessNumberApi.Endpoints;

// Lapisan HTTP: hanya menerjemahkan HTTP Request -> GameService -> HTTP Response
public static class GameEndpoints
{
    // Extension method agar bisa dipanggil rapi dari Program.cs: app.MapGameEndpoints()
    public static void MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        // Kelompokkan semua endpoint game di bawah awalan URL /api/game
        var group = app.MapGroup("/api/game")
            .WithTags("Game");

        // Endpoint 1: Mulai game baru -> POST /api/game/start
        group.MapPost("/start", (GameService gameService) =>
        {
            var game = gameService.StartGame();
            return Results.Created($"/api/game/{game.GameId}", game);
        })
        .WithName("StartGame");

        // Endpoint 2: Kirim tebakan -> POST /api/game/{id}/guess
        group.MapPost("/{id:guid}/guess", (Guid id, GuessRequest request, GameService gameService) =>
        {
            var result = gameService.MakeGuess(id, request.Guess);

            // Sesi tidak ditemukan -> HTTP 404
            if (!result.Found)
            {
                return Results.NotFound(new { error = result.Error });
            }

            // Input tidak valid atau game sudah selesai -> HTTP 400
            if (!result.IsValid)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            // Tebakan berhasil diproses -> HTTP 200 + GameResponse
            return Results.Ok(result.Response);
        })
        .WithName("MakeGuess");
    }
}