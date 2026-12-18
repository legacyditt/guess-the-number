using GuessNumberApi.DTOs;

namespace GuessNumberApi.Services.Interfaces;

/// <summary>
/// Handles user registration and credential verification.
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
}