using System.Net;
using System.Text.Json;
using OnOffboardingApi.Core.Exceptions;

namespace OnOffboardingApi.API.Middleware;

// this middleware catches exceptions thrown by the services and turns them into proper HTTP responses
// instead of letting them bubble up as 500 errors
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // let the request go through the pipeline
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            // if something was not found, return 404
            _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
            await WriteErrorResponse(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (ValidationException ex)
        {
            // if validation failed, return 400 with the list of errors
            _logger.LogWarning(ex, "Validation failed: {Message}", ex.Message);
            await WriteValidationErrorResponse(context, ex.Errors);
        }
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected or aborted; let the host complete without a JSON error body.
            _logger.LogDebug(ex, "Request aborted: {Path}", context.Request.Path.Value);
            throw;
        }
        catch (OperationCanceledException ex)
        {
            // Often SQL connection open timeout or overload on Azure SQL when not tied to RequestAborted.
            _logger.LogWarning(ex, "Operation canceled (timeout or unavailable): {Path}", context.Request.Path.Value);
            await WriteErrorResponse(
                context,
                HttpStatusCode.ServiceUnavailable,
                "The database did not respond in time or the connection was lost. Check Azure SQL firewall rules, that the server is running, and your network, then try again.");
        }
        catch (Exception ex)
        {
            // anything else is a 500
            _logger.LogError(ex, "An unexpected error occurred: {Message}", ex.Message);
            await WriteErrorResponse(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = (int)statusCode,
            message = message
        };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }

    private static async Task WriteValidationErrorResponse(HttpContext context, List<string> errors)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = 400,
            message = "Validation failed.",
            errors = errors
        };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}
