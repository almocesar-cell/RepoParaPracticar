using Humanizer;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// String extensions implementing snake_case and pluralization for database naming.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public static class StringExtensions
{
    /// <summary>Converts a string into snake_case.</summary>
    /// <param name="text">Input string.</param>
    /// <returns>Snake-case string.</returns>
    public static string ToSnakeCase(this string text) =>
        string.IsNullOrWhiteSpace(text) ? text : text.Underscore();

    /// <summary>Converts a singular identifier to its plural form.</summary>
    /// <param name="text">Singular identifier.</param>
    /// <returns>Pluralized identifier.</returns>
    public static string ToPlural(this string text) =>
        string.IsNullOrWhiteSpace(text) ? text : text.Pluralize(false);
}
