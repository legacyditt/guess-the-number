using GuessNumberApi.Models;

namespace GuessNumberApi.Services.Interfaces;

/// <summary>
/// Generates signed JWT access tokens for authenticated users.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Creates a signed JWT token for <paramref name="user"/>.
    /// </summary>
    /// <param name="user">Authenticated user entity.</param>
    /// <returns>The serialized JWT string and its UTC expiration timestamp.</returns>
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}