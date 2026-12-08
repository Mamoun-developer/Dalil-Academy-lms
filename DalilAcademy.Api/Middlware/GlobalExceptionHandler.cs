using DalilAcademy.Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.Api.Middlware
{
    public class GlobalExceptionHandler(
        IProblemDetailsService problemDetails,
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                ValidationException => (400, "Validation failed"),
                NotFoundException => (404, "Resource not found"),
                ConflictException => (409, "Conflict"),
                PaymentFailedException => (400, "Payment failed"),
                HttpRequestException => (503, "Service unavailable"),
                _ => (500, "An unexpected error occurred")
            };

            if (status == 500) logger.LogError(exception, "Unhandled exception");

            context.Response.StatusCode = status;

            var detail = exception switch
            {
                NotFoundException or ConflictException or PaymentFailedException => exception.Message,
                HttpRequestException => "Payment gateway is currently unreachable.",
                _ => null
            };

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };

            if (exception is ValidationException ve)
                problem.Extensions["errors"] = ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            return await problemDetails.TryWriteAsync(new() { HttpContext = context, ProblemDetails = problem });
        }
    }
}