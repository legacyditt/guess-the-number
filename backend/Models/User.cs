using System.ComponentModel.DataAnnotations;
using GuessNumberApi.Common;

namespace GuessNumberApi.Models;

/// <summary>
/// Represents a registered player or administrator account.
/// </summary>
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = AppRoles.Player;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Game sessions played by this user.
    /// </summary>
    public ICollection<GameSession> GameSessions { get; set; } = [];
}