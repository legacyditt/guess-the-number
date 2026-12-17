namespace GuessNumberApi.Common;

/// <summary>
/// Standard API response envelope for all HTTP endpoints.
/// </summary>
/// <typeparam name="T">Type of the response payload when the request succeeds.</typeparam>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    /// <summary>
    /// Field-level validation errors keyed by property name. Populated only on validation failures.
    /// </summary>
    public IDictionary<string, string[]>? Errors { get; set; }

    /// <summary>
    /// Creates a successful response wrapping <paramref name="data"/>.
    /// </summary>
    /// <param name="data">Payload returned to the client.</param>
    /// <param name="message">Optional human-readable status message.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> with <see cref="Success"/> set to <c>true</c>.</returns>
    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    /// <summary>
    /// Creates a failed response without a payload.
    /// </summary>
    /// <param name="message">Safe error message for the client.</param>
    /// <param name="errors">Optional field-level validation errors.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> with <see cref="Success"/> set to <c>false</c>.</returns>
    public static ApiResponse<T> Fail(string message, IDictionary<string, string[]>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors
    };
}