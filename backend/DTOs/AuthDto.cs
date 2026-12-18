using System.ComponentModel.DataAnnotations;

namespace GuessNumberApi.DTOs;

/// <summary>
/// Request payload for registering a new player account.
/// </summary>
public class RegisterRequestDto
{
    [Required]
    [MinLength(5)]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Request payload for authenticating an existing user.
/// </summary>
public class LoginRequestDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Authentication result containing the signed JWT access token and user metadata.
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}