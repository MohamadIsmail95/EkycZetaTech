using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using Zkyc.Client.Implementations.Helper;

namespace Zkyc.Client.Api.Middlewares
{
    public sealed class GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = ex.StatusCode;
                context.Response.ContentType = "application/json";

                var problemDetails = new ValidationProblemDetails(ex.Errors)
                {
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Title = ex.Message,
                    Status = ex.StatusCode,
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }
    }
}