using System.Globalization;

namespace NaftifineCalculator.Core;

/// <summary>Reads numbers the user types, accepting both a comma and a dot as the decimal separator.</summary>
public static class NumberInput
{
    private const NumberStyles Styles =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    /// <summary>
    /// Parses <paramref name="text"/>. Blank text is valid and gives a null <paramref name="value"/>.
    /// Returns false when the text is not a number.
    /// </summary>
    public static bool TryParse(string? text, out decimal? value)
    {
        value = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (decimal.TryParse(text.Replace(',', '.'), Styles, CultureInfo.InvariantCulture, out var parsed))
        {
            value = parsed;
            return true;
        }

        return false;
    }
}
