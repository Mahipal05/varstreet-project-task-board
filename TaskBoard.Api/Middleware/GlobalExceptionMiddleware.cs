using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;

namespace TaskBoard.Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException exception)
        {
            context.Response.StatusCode = exception.StatusCode;
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponse(exception.Message, exception.Errors);
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions));
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Database update error.");

            context.Response.StatusCode = StatusCodes.Status409Conflict;
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponse("The requested change conflicts with existing data.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception.");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponse("An unexpected error occurred.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions));
        }
    }
}
