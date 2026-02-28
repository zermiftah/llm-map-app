using System.Text.Json;

namespace LlmMapsBackend.Middleware;

public class ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception at {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, error) = ex switch
        {
            InvalidOperationException when ex.Message.Contains("Ollama") => (503, ex.Message),
            TimeoutException => (504, ex.Message),
            _ => (500, "Internal server error")
        };

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            success = false,
            error,
            timestamp = DateTime.UtcNow.ToString("o")
        }));
    }
}