using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using Portchain.BerthManagement.Platform.u20241f027.Resources;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Interfaces.Rest.Resources;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Interfaces.Rest.Middleware;

/// <summary>
/// Middleware catching domain and validation exceptions and returning localized HTTP responses.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public class GlobalExceptionHandlingMiddleware(
    RequestDelegate next,
    IStringLocalizer<SharedResource> localizer)
{
    /// <summary>Invokes the next middleware and handles any unhandled exceptions.</summary>
    /// <param name="context">Current HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, key) = exception switch
        {
            KeyNotFoundException notFoundEx => (HttpStatusCode.NotFound, ExtractKey(notFoundEx.Message)),
            ArgumentException argEx => (HttpStatusCode.BadRequest, ExtractKey(argEx.Message)),
            InvalidOperationException conflictEx => (HttpStatusCode.Conflict, ExtractKey(conflictEx.Message)),
            _ => (HttpStatusCode.InternalServerError, "UnexpectedError")
        };

        var localized = localizer[key];
        var message = localized.ResourceNotFound ? exception.Message : localized.Value;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new ErrorResource((int)statusCode, message);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }

    private static string ExtractKey(string rawMessage)
    {
        var parenIndex = rawMessage.IndexOf(" (Parameter", StringComparison.Ordinal);
        return parenIndex > 0 ? rawMessage[..parenIndex].Trim() : rawMessage.Trim();
    }
}
