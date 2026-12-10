namespace NaftifineCalculator.Core;

/// <summary>The rounding policy for Weighed amounts.</summary>
public static class Rounding
{
    /// <summary>
    /// Rounds a mass to 0.01 g, half away from zero («школьное»: 12.345 → 12.35),
    /// not .NET's default banker's rounding.
    /// </summary>
    public static decimal ToHundredthGram(decimal grams) =>
        Math.Round(grams, 2, MidpointRounding.AwayFromZero);
}
