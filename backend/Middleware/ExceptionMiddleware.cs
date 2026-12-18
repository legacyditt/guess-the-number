using GuessNumberApi.Common;

namespace GuessNumberApi.Middleware;

/// <summary>
/// Global exception-handling middleware that converts unhandled exceptions
/// into standardized <see cref="ApiResponse{T}"/> JSON responses.
/// </summary>
/// <param name="next">Next delegate in the ASP.NET Core HTTP request pipeline.</param>
/// <param name="logger">Logger used to record unexpected server failures.</param>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionMiddleware> _logger = logger;

    /// <summary>
    /// Executes the downstream request pipeline inside a global try-catch boundary.
    /// </summary>
    /// <param name="context">Current HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            await WriteAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            // Log full exception server-side, but return a generic message to avoid leaking internals.
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Terjadi kesalahan pada server. Silakan coba lagi."
            );
        }
    }

    private static Task WriteAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
    }
}