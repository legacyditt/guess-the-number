using System.Security.Claims;
using Asp.Versioning;
using GuessNumberApi.Common;
using GuessNumberApi.DTOs;
using GuessNumberApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuessNumberApi.Controllers.v1;

/// <summary>
/// Exposes versioned endpoints for playing guess-the-number and viewing the leaderboard.
/// </summary>
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/game")]
[Authorize]
public class GameController(IGameService gameService) : ControllerBase
{
    /// <summary>
    /// Starts a new game session for the authenticated player.
    /// </summary>
    [HttpPost("start")]
    public async Task<IActionResult> StartGame()
    {
        var userId = GetUserId();
        var result = await gameService.StartGameAsync(userId);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<GameDto>.Ok(result, "Game dimulai."));
    }

    /// <summary>
    /// Submits a guess for an existing game session owned by the current player.
    /// </summary>
    [HttpPost("{id:guid}/guess")]
    public async Task<IActionResult> MakeGuess(Guid id, [FromBody] GuessRequestDto dto)
    {
        var userId = GetUserId();
        var result = await gameService.MakeGuessAsync(id, userId, dto.Guess);
        return Ok(ApiResponse<GameDto>.Ok(result));
    }

    /// <summary>
    /// Returns the top winning scores sorted by fewest attempts.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int limit = 10)
    {
        var result = await gameService.GetLeaderboardAsync(limit);
        return Ok(ApiResponse<IReadOnlyList<LeaderboardEntryDto>>.Ok(result));
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(rawId, out var userId))
        {
            throw new AppException("Token tidak valid.", StatusCodes.Status401Unauthorized);
        }

        return userId;
    }
}