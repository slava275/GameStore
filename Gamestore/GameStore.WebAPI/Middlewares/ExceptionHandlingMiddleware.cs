using GameStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GameStore.WebAPI.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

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

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/problem+json";

        var statusCode = ex switch
        {
            EntityNotFoundException => StatusCodes.Status404NotFound,
            RecordAlreadyExistsException => StatusCodes.Status409Conflict,
            EntityInUseException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = ex switch
            {
                EntityNotFoundException => "Entity not found",
                RecordAlreadyExistsException => "Record already exists",
                EntityInUseException => "Entity is in use",
                _ => "An unexpected error occurred"
            },
            Detail = ex.Message,
            Instance = context.Request.Path,
            Type = ex switch
            {
                EntityNotFoundException => "https://tools.ietf.org/html/rfc7231#section-6.5.4", // Специфікація для 404
                RecordAlreadyExistsException => "https://tools.ietf.org/html/rfc7231#section-6.5.8", // Специфікація для 409
                EntityInUseException => "https://tools.ietf.org/html/rfc7231#section-6.5.8", // Специфікація для 409
                _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1" // Специфікація для 500
            }
        };

        var payload = JsonSerializer.Serialize(problemDetails);

        return context.Response.WriteAsync(payload);
    }
}
