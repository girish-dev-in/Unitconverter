using System.Text.Json;
using UnitConverter.Application.Exceptions;

namespace UnitConverter.Api.Middleware;

/// <summary>
/// Middleware for handling exceptions and converting them to appropriate HTTP responses.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the ExceptionHandlingMiddleware class.
    /// </summary>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var response = new ProblemDetails();

        switch (exception)
        {
            case UnitNotFoundException unitNotFoundException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Status = StatusCodes.Status400BadRequest;
                response.Type = "https://api.example.com/errors/unit-not-found";
                response.Title = "Unit Not Found";
                response.Detail = unitNotFoundException.Message;
                break;

            case IncompatibleUnitsException incompatibleUnitsException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Status = StatusCodes.Status400BadRequest;
                response.Type = "https://api.example.com/errors/incompatible-units";
                response.Title = "Incompatible Units";
                response.Detail = incompatibleUnitsException.Message;
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Status = StatusCodes.Status500InternalServerError;
                response.Type = "https://api.example.com/errors/internal-server-error";
                response.Title = "Internal Server Error";
                response.Detail = "An unexpected error occurred. Please try again later.";
                break;
        }

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return context.Response.WriteAsync(jsonResponse);
    }
}

/// <summary>
/// ProblemDetails model for error responses.
/// </summary>
public class ProblemDetails
{
    /// <summary>
    /// Gets or sets the type.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the status code.
    /// </summary>
    public int? Status { get; set; }

    /// <summary>
    /// Gets or sets the detail message.
    /// </summary>
    public string? Detail { get; set; }
}
