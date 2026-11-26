using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using COIN.Application.Common.Exceptions;
using COIN.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace COIN.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleExceptionAsync(context, ex, _logger);
        }
    }

    private static Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        context.Response.ContentType = "application/json";
        object response = new { error = exception.Message };

        switch (exception)
        {
            case ValidationException validationEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = new { errors = validationEx.Errors.Select(e => e.ErrorMessage) };
                break;

            case DomainException domainEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = new { error = domainEx.Message };
                break;

            case NotFoundException notFoundEx:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response = new { error = notFoundEx.Message };
                break;

            default:
                logger.LogError(exception, "Error interno al procesar la solicitud.");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response = new { error = "Ocurrió un error interno en el servidor." };
                break;
        }

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
