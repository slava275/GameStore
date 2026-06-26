using FluentValidation;
using GameStore.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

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
            ArgumentException => StatusCodes.Status400BadRequest,
            ValidationException => StatusCodes.Status400BadRequest,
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
                ValidationException => "Validation error",
                ArgumentException => "Invalid argument",
                _ => "An unexpected error occurred"
            },
            Detail = ex is ValidationException ? "One or more validation failures have occurred." : ex.Message,
            Instance = context.Request.Path,
            Type = ex switch
            {
                EntityNotFoundException => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                RecordAlreadyExistsException => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                EntityInUseException => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                ValidationException => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                ArgumentException => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
            }
        };

        if (ex is ValidationException validationException)
        {
            var validationErrors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            problemDetails.Extensions.Add("errors", validationErrors);
        }

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var payload = JsonSerializer.Serialize(problemDetails, jsonOptions);

        return context.Response.WriteAsync(payload);
    }
}