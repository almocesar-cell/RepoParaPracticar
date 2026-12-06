using System.Text.RegularExpressions;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>
/// String helper extensions for ASP.NET Core route naming.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public static partial class StringExtensions
{
    /// <summary>Converts a PascalCase string into lowercase kebab-case.</summary>
    /// <param name="text">Input text.</param>
    /// <returns>Kebab-case formatted string.</returns>
    public static string ToKebabCase(this string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return KebabCaseRegex().Replace(text, "-$1").Trim().ToLowerInvariant();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}
