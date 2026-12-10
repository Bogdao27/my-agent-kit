namespace NaftifineCalculator.Core;

public enum IssueSeverity
{
    /// <summary>The calculation is shown and can be printed, but something looks wrong.</summary>
    Warning,

    /// <summary>The Weighed amounts are wrong or missing; the Weighing sheet must not be printed.</summary>
    Error,
}

public enum IssueKind
{
    /// <summary>The Series mass is empty, not a number, or not greater than zero.</summary>
    InvalidSeriesMass,

    /// <summary>A Share is not a number or is negative.</summary>
    InvalidShare,

    /// <summary>
    /// The Balance component's Share or Weighed amount is negative: the other Shares exceed 100 %, or they fit
    /// but the other Weighed amounts, each rounded to 0.01 g, exceed the Series mass.
    /// </summary>
    NegativeBalance,

    /// <summary>There is no Balance component and the Shares do not add up to 100 %.</summary>
    SharesNotHundred,

    /// <summary>The acid follows the chitosan, but «Хитозан» has no Acid ratio and no manual acid Share was chosen.</summary>
    AcidRatioRequired,
}

/// <summary>A warning or error about the current calculation, with a message for the user in Russian.</summary>
/// <param name="ComponentName">The Component the issue is about, or null when it concerns the whole calculation.</param>
public sealed record CalculationIssue(IssueSeverity Severity, IssueKind Kind, string Message, string? ComponentName = null);
