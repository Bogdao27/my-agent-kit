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
public sealed record WeighingSheetRow(int Number, string ComponentName, decimal? Share, decimal? WeighedAmount);
