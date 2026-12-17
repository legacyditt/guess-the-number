namespace GuessNumberApi.Common;

/// <summary>
/// Represents an expected domain or business-rule failure thrown from the service layer
/// and translated into an HTTP error response by <see cref="Middleware.ExceptionMiddleware"/>.
/// </summary>
/// <param name="message">Client-safe error message.</param>
/// <param name="statusCode">HTTP status code to return (defaults to 400 Bad Request).</param>
public class AppException(string message, int statusCode = StatusCodes.Status400BadRequest)
    : Exception(message)
{
    /// <summary>
    /// HTTP status code associated with this failure.
    /// </summary>
    public int StatusCode { get; } = statusCode;
}