using System.Globalization;

namespace NaftifineCalculator.Core;

/// <summary>How numbers are written for the user: Russian decimal comma.</summary>
public static class Format
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>A Share in %, with as many decimals as it has (up to 4): «12,5», «85».</summary>
    public static string Percent(decimal share) => share.ToString("0.####", Culture);

    /// <summary>A mass in grams with exactly two decimals: «12,35».</summary>
    public static string Grams(decimal grams) => grams.ToString("0.00", Culture);
}
