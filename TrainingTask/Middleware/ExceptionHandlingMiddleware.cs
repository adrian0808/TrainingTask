using System.Net;
using System.Text.Json;
using Common.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace TrainingTask.Middleware;

/// <summary>
/// Middleware przechwytujące wyjątki i zwracające ujednolicony format odpowiedzi błędów.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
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
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
            return;

        var (statusCode, errors) = exception switch
        {
            ValidationException ex => (HttpStatusCode.BadRequest, ex.Errors
                .Select(e => new ErrorItem(e.PropertyName ?? "Value", e.ErrorMessage))
                .ToList()),
            EmptyValueException ex => (HttpStatusCode.BadRequest, new List<ErrorItem>
                { new(ex.ParameterName ?? "Value", ex.Message) }),
            InvalidFormatException ex => (HttpStatusCode.BadRequest, new List<ErrorItem>
                { new(ex.ParameterName ?? "Value", ex.Message) }),
            DuplicateValueException ex => (HttpStatusCode.Conflict, new List<ErrorItem>
                { new(ex.ParameterName ?? "Value", ex.Message) }),
            EntityNotFoundException ex => (HttpStatusCode.NotFound, new List<ErrorItem>
                { new(ex.EntityTypeName, ex.Message) }),
            _ => (HttpStatusCode.InternalServerError, new List<ErrorItem>
                { new("Error", "Wystąpił nieoczekiwany błąd serwera.") })
        };

        if ((int)statusCode >= 500)
            _logger.LogError(exception, "Nieobsłużony wyjątek");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse(errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private record ErrorItem(string Property, string Message);

    private record ErrorResponse(IReadOnlyList<ErrorItem> Errors);
}
