using System.Net;
using System.Text.Json;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.API.Middleware;

/// <summary>
/// Global exception handler middleware — catches all unhandled exceptions
/// and returns a standardised JSON error response.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = exception switch
        {
            NotFoundException nfe =>
                (HttpStatusCode.NotFound, nfe.Message, (IEnumerable<string>?)null),

            DomainValidationException dve =>
                (HttpStatusCode.BadRequest, dve.Message,
                 dve.Errors.SelectMany(e => e.Value)),

            UnauthorizedAccessException uae =>
                (HttpStatusCode.Unauthorized, uae.Message, null),

            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", null)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            success = false,
            message,
            errors
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
