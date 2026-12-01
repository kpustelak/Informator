using Informator.Application.Common.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Informator.Api.ExceptionHandling;

public sealed partial class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = MapException(exception);
        var path = httpContext.Request.Path;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            LogServerError(logger, exception, path);
        }
        else
        {
            LogClientError(logger, statusCode, path, exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Instance = path,
            Detail = GetSafeDetail(exception, statusCode)
        };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static (int StatusCode, string Title) MapException(Exception exception) => exception switch
    {
        AppException appException => appException.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation failed"),
            ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        },
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
            => (StatusCodes.Status409Conflict, "Conflict"),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
    };


    private string? GetSafeDetail(Exception exception, int statusCode)
    {
        if (exception is AppException)
        {
            return exception.Message;
        }

        if (statusCode == StatusCodes.Status409Conflict)
        {
            return "The resource already exists.";
        }

        return environment.IsDevelopment() ? exception.Message : null;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Request to {Path} failed with {StatusCode}: {Reason}")]
    private static partial void LogClientError(ILogger logger, int statusCode, PathString path, string reason);

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception for {Path}")]
    private static partial void LogServerError(ILogger logger, Exception exception, PathString path);
}
