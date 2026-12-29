using Application;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api
{
    internal sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ProblemDetails? problem = exception switch
            {
                ValidationException v => new ValidationProblemDetails(
                   v.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                        )
                {
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Validation failed"
                },
                NotFoundException => new() { Status = StatusCodes.Status404NotFound, Detail = exception.Message },
                DuplicateException => new() { Status = StatusCodes.Status409Conflict, Detail = exception.Message },
                BusinessRuleException => new() { Status = StatusCodes.Status400BadRequest, Detail = exception.Message },
                DbUpdateConcurrencyException => new()
                {
                    Status = StatusCodes.Status409Conflict,
                    Detail = "This record was changed by someone else. Reload and try again."
                },
                DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } => new()
                {
                    Status = StatusCodes.Status409Conflict,
                    Detail = "A record with the same unique value already exists."
                },
                _ => null
            };

            if (problem is null)
                return false;

            httpContext.Response.StatusCode = problem.Status!.Value;
            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
        }
    }
}
