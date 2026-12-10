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
}

/// <summary>One Component of the Composition, in order of addition.</summary>
/// <param name="Number">Position in the order of addition, from 1 («№»).</param>
/// <param name="Share">The Share in % (w/w) as used in the calculation; an empty entry counts as 0.</param>
/// <param name="WeighedAmount">In grams, rounded to 0.01 g; null when it cannot be calculated.</param>
/// <param name="ShareReason">Why the Share was computed rather than entered; null when the user entered it.</param>
public sealed record WeighingSheetRow(
    int Number,
    string ComponentName,
    decimal? Share,
    decimal? WeighedAmount,
    ComputedShareReason? ShareReason = null)
{
    /// <summary>True for the Balance component («до 100 %»).</summary>
    public bool IsBalance => ShareReason == ComputedShareReason.Balance;
}

/// <summary>Why a row's Share is computed by the program and its Share field is locked.</summary>
public enum ComputedShareReason
{
    /// <summary>The Balance component: 100 % minus the other Shares («до 100 %»).</summary>
    Balance,
}
