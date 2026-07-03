using Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.Exceptions;

internal class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails = exception switch
        {
            ValidationException ex => new ProblemDetails
            {
                Title = "Validation Error",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            },

            NotFoundException ex => new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            },

            _ => new ProblemDetails
            {
                Title = "Server Error Please Try Again Later",
                Detail = "An Unhandled exception occurred. Please try again later",
                Status = StatusCodes.Status500InternalServerError
            }
        };

        context.Response.StatusCode = problemDetails.Status!.Value;

        await problemDetailsService.WriteAsync(new ProblemDetailsContext()
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problemDetails
        });
        
        return true;
    }
}
