using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AppointMe.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetails,
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _problemDetails = problemDetails;
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int status;
        string title;
        string detail;

        if (exception is BadRequestException) // неверный запрос - 400
        {
            status = StatusCodes.Status400BadRequest;
            title = "Bad request";
            detail = exception.Message;
        }
        else if (exception is NotFoundException) // не найдено - 404
        {
            status = StatusCodes.Status404NotFound;
            title = "Not found";
            detail = exception.Message;
        }
        else if (exception is ForbiddenException) // нет прав - 403
        {
            status = StatusCodes.Status403Forbidden;
            title = "Forbidden";
            detail = exception.Message;
        }
        else if (exception is ConflictException) // конфликт - 409
        {
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = exception.Message;
        }
        
        else if (exception is DbUpdateConcurrencyException) // запись уже изменил другой - 409
        {
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = "The data was changed by someone else, please try again.";
        }

        else if (FindPostgresError(exception)?.SqlState == PostgresErrorCodes.UniqueViolation) // такое уже есть (23505) - 409
        {
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = "This data already exists.";
        }

        else if (FindPostgresError(exception)?.SqlState == PostgresErrorCodes.ForeignKeyViolation) // используется другими (23503) - 409
        {
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = "This data is used by other records and can't be changed or deleted.";
        }

        else // непонятная ошибка - 500
        {
            status = StatusCodes.Status500InternalServerError;
            title = "Server error";
            detail = _environment.IsDevelopment()
                ? exception.Message
                : "Something went wrong. Please try again later.";
        }

        // событие для одновременной записи
        if (exception is DbUpdateConcurrencyException
            || FindPostgresError(exception)?.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            _logger.LogWarning("Concurrency conflict on {Method} {Path}: {ExceptionType}",
                httpContext.Request.Method, httpContext.Request.Path, exception.GetType().Name);
        }

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning("{Status} on {Method} {Path}: {Detail}",
                status, httpContext.Request.Method, httpContext.Request.Path, detail);
        }

        httpContext.Response.StatusCode = status;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            }
        });
    }

    // ошибка Postgre или внутри DbUpdateException
    private static PostgresException? FindPostgresError(Exception exception)
    {
        if (exception is PostgresException pg)
        {
            return pg;
        }

        return exception.InnerException as PostgresException;
    }
}
