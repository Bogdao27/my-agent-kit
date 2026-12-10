namespace NaftifineCalculator.Core;

/// <summary>The result of a calculation: everything the window and the printed Weighing sheet show.</summary>
/// <param name="Total">Sum of the Weighed amounts («Итого»); null when the amounts cannot be calculated.</param>
public sealed record WeighingSheet(
    string SeriesNumber,
    DateOnly Date,
    decimal? SeriesMass,
    IReadOnlyList<WeighingSheetRow> Rows,
    decimal? Total,
    IReadOnlyList<CalculationIssue> Issues)
{
    public bool HasErrors => Issues.Any(i => i.Severity == IssueSeverity.Error);

    /// <summary>
    /// The Weighing sheet may be printed: the Composition is not empty and there are no errors.
    /// A warning alone does not prevent it.
    /// </summary>
    public bool CanPrint => Rows.Count > 0 && !HasErrors;

    /// <summary>
    /// The acid follows the chitosan but «Хитозан» has no Acid ratio: the window asks for one
    /// (<see cref="CalculationModel.SetAcidRatio"/>) or for a manual acid Share
    /// (<see cref="CalculationModel.SetAcidShareManually"/>).
    /// </summary>
    public bool AcidRatioRequired => Issues.Any(i => i.Kind == IssueKind.AcidRatioRequired);
}

/// <summary>One Component of the Composition, in order of addition.</summary>
/// <param name="Number">Position in the order of addition, from 1 («№»).</param>
/// <param name="Share">The Share in % (w/w) as used in the calculation; an empty entry counts as 0.</param>
/// <param name="WeighedAmount">In grams, rounded to 0.01 g; null when it cannot be calculated.</param>
/// <param name="ShareReason">Why the Share was computed rather than entered; null when the user entered it.</param>
/// <param name="Breakdown">
/// For a Solution component with a Weighed amount: its Starting substance, then water, adding up exactly
/// to <paramref name="WeighedAmount"/>. Empty otherwise.
/// </param>
public sealed record WeighingSheetRow(
    int Number,
    string ComponentName,
    decimal? Share,
    decimal? WeighedAmount,
    ComputedShareReason? ShareReason,
    IReadOnlyList<BreakdownLine> Breakdown)
{
    /// <summary>True for the Balance component («до 100 %»).</summary>
    public bool IsBalance => ShareReason == ComputedShareReason.Balance;
}

/// <summary>One part of a Solution component's Weighed amount, shown under it.</summary>
/// <param name="Name">The Starting substance, e.g. «HCl 36 %», or «Вода».</param>
/// <param name="WeighedAmount">In grams, rounded to 0.01 g.</param>
public sealed record BreakdownLine(BreakdownPart Part, string Name, decimal WeighedAmount);

public enum BreakdownPart
{
    StartingSubstance,
    Water,
}

/// <summary>Why a row's Share is computed by the program and its Share field is locked.</summary>
public enum ComputedShareReason
{
    /// <summary>The Balance component: 100 % minus the other Shares («до 100 %»).</summary>
    Balance,

    /// <summary>«HCl, 5-% раствор» next to «Хитозан»: its Weighed amount follows the chitosan's and the Acid ratio («по хитозану»).</summary>
    ByChitosan,
}
