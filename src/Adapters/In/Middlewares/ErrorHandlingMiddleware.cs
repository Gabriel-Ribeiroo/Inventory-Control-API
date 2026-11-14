namespace Adapters.In.Middlewares;

using Core.Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public sealed record ErrorResponse(string Code, string Message, List<string> Errors) {}

public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (status, response) = Map(ex);

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.Clear();
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(response, context.RequestAborted);
        }
    }

    private static (int Status, ErrorResponse Response) Map(Exception ex) => ex switch
    {
        ValidationException e => (StatusCodes.Status400BadRequest, FromDomain(e)),
        NotFoundException e => (StatusCodes.Status404NotFound, FromDomain(e)),
        UnauthorizedException e => (StatusCodes.Status401Unauthorized, FromDomain(e)), 
        ConflictException e => (StatusCodes.Status409Conflict, FromDomain(e)),
        DomainException e => (StatusCodes.Status422UnprocessableEntity, FromDomain(e)),
        _ => (
            StatusCodes.Status500InternalServerError,
            new ErrorResponse("INTERNAL_ERROR", "An unexpected error occurred", ["An unexpected error occurred"])
        ),
    };

    private static ErrorResponse FromDomain(DomainException e) =>
        new(e.Code, e.Message, e.Errors is { Count: > 0 } errors ? errors : [e.Message]);

}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ErrorHandlingMiddleware>();
}
