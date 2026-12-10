using Humanizer;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Text helpers for the database naming convention.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class StringExtensions
{
    /// <summary>Converts a name to snake_case.</summary>
    public static string ToSnakeCase(this string text) =>
        string.Concat(text.Select((character, index) =>
                index > 0 && char.IsUpper(character) && char.IsLower(text[index - 1])
                    ? $"_{character}"
                    : character.ToString()))
            .ToLowerInvariant();

    /// <summary>Converts a name to its plural form.</summary>
    public static string ToPlural(this string text) => text.Pluralize(false);
}
