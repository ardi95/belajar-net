using System.Text.Json;
using belajar_net.src.Models.Responses;
using belajar_net.src.Validation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace belajar_net.src.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ApiValidationException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, exception.Errors);
        }
        catch (ResourceNotFoundException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status404NotFound, [exception.Message]);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, ["The email already exists!"]);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled exception while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, ["Internal server error."]);
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, IReadOnlyCollection<string> errors)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = new ErrorResponse(errors.Count == 0 ? ["The request failed."] : errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, SerializerOptions));
    }
}
