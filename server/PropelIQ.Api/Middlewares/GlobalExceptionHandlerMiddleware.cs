using System.Net;
using System.Text.Json;
using PropelIQ.Api.Models;

namespace PropelIQ.Api.Middlewares;

public sealed class GlobalExceptionHandlerMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlerMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteErrorResponseAsync(context, ex);
        }
    }

    private Task WriteErrorResponseAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        // Never expose internal details in production
        var message = env.IsProduction()
            ? "An unexpected error occurred."
            : ex.Message;

        var body = JsonSerializer.Serialize(new ApiErrorResponse(500, message));
        return context.Response.WriteAsync(body);
    }
}
