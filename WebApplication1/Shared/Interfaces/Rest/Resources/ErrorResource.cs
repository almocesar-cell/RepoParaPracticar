namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Interfaces.Rest.Resources;

/// <summary>
/// Standard JSON error payload returned when validation or domain errors occur.
/// </summary>
/// <param name="StatusCode">HTTP status code.</param>
/// <param name="Message">Localized error message.</param>
/// <remarks>César Alejandro Alca Morán</remarks>
public record ErrorResource(int StatusCode, string Message);
