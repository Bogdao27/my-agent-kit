using System.Globalization;

namespace NaftifineCalculator.Core;

/// <summary>How numbers are written for the user: Russian decimal comma.</summary>
public static class Format
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>Decimals a Share is shown with, at most.</summary>
    public const int PercentDecimals = 4;

    /// <summary>A Share in %, with as many decimals as it has (up to 4): «12,5», «85».</summary>
    public static string Percent(decimal share) => share.ToString("0.####", Culture);

    /// <summary>A Share rounded to the precision <see cref="Percent"/> shows.</summary>
    public static decimal RoundPercent(decimal share) =>
        Math.Round(share, PercentDecimals, MidpointRounding.AwayFromZero);

    /// <summary>A mass in grams with exactly two decimals: «12,35».</summary>
    public static string Grams(decimal grams) => grams.ToString("0.00", Culture);

    /// <summary>The label of a computed Share, the same in the window and on the Weighing sheet; empty for an entered one.</summary>
    public static string ShareReason(ComputedShareReason? reason) => reason switch
    {
        ComputedShareReason.Balance => "до 100 %",
        ComputedShareReason.ByChitosan => "по хитозану",
        _ => "",
    };

    /// <summary>A breakdown part as it is named under its Solution component: «в т. ч. HCl 36 %».</summary>
    public static string BreakdownName(string partName) => $"в т. ч. {partName}";
}
