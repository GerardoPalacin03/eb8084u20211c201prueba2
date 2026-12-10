using System.Text.RegularExpressions;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>Text helpers for route names.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static partial class StringExtensions
{
    /// <summary>Converts a name to kebab-case.</summary>
    public static string ToKebabCase(this string text) =>
        KebabCaseRegex().Replace(text, "-$1").Trim().ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}
