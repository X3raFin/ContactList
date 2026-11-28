using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ContactListBackend.Exceptions
{
    // Globalna obsługa wyjątków, odpowiednik @ControllerAdvice ze Springa.
    // Wyjątek z serwisu przerywa serwis i kontroler, a UseExceptionHandler przekazuje go tutaj.
    public class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Wybór kodu po typie wyjątku. Każdy inny wyjątek (np. awaria bazy) daje 500
            // z ogólnym komunikatem, a szczegóły trafiają tylko do logów, nie do klienta.
            var (status, title) = exception switch
            {
                UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message),
                NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                ConflictException => (StatusCodes.Status409Conflict, exception.Message),
                BusinessRuleException => (StatusCodes.Status400BadRequest, exception.Message),
                _ => (StatusCodes.Status500InternalServerError, "Wystąpił nieoczekiwany błąd.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Nieobsłużony wyjątek");

            httpContext.Response.StatusCode = status;
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails { Status = status, Title = title },
                Exception = exception
            });
        }
    }
}
