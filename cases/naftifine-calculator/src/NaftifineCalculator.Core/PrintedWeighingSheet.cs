namespace NaftifineCalculator.Core;

/// <summary>
/// The text of the printed Weighing sheet, in Russian, built from a <see cref="WeighingSheet"/>.
/// The App's print code only lays it out on paper.
/// </summary>
/// <param name="Header">Series number, date and Series mass, one per line.</param>
/// <param name="ColumnHeaders">«№ · Компонент · Доля, % · Навеска, г».</param>
/// <param name="Lines">The table body: Components in order of addition, each Solution component followed by
/// its breakdown, then «Итого».</param>
public sealed record PrintedWeighingSheet(
    string Title,
    IReadOnlyList<string> Header,
    IReadOnlyList<string> ColumnHeaders,
    IReadOnlyList<PrintedLine> Lines)
{
    public static PrintedWeighingSheet From(WeighingSheet sheet)
    {
        var lines = new List<PrintedLine>();
        foreach (var row in sheet.Rows)
        {
            lines.Add(new PrintedLine(
                PrintedLineKind.Component,
                row.Number.ToString(Format.Culture),
                row.ComponentName,
                row.Share is { } share ? Format.Percent(share) : "",
                Format.ShareReason(row.ShareReason),
                Amount(row.WeighedAmount)));
            lines.AddRange(row.Breakdown.Select(part => new PrintedLine(
                PrintedLineKind.Breakdown, "", Format.BreakdownName(part.Name), "", "", Format.Grams(part.WeighedAmount))));
        }

        lines.Add(new PrintedLine(PrintedLineKind.Total, "", "Итого", "", "", Amount(sheet.Total)));

        return new PrintedWeighingSheet(
            "Лист навесок",
            [
                $"Серия № {sheet.SeriesNumber}",
                $"Дата: {sheet.Date.ToString("dd.MM.yyyy", Format.Culture)}",
                $"Масса серии: {Amount(sheet.SeriesMass)} г",
            ],
            ["№", "Компонент", "Доля, %", "Навеска, г"],
            lines);
    }

    private static string Amount(decimal? grams) => grams is { } g ? Format.Grams(g) : "—";
}

/// <summary>One line of the printed table; every cell is ready-made text, empty when the column has nothing.</summary>
/// <param name="ShareNote">Why the Share was computed: «до 100 %» or «по хитозану»; empty when it was entered.</param>
public sealed record PrintedLine(
    PrintedLineKind Kind,
    string Number,
    string Name,
    string Share,
    string ShareNote,
    string WeighedAmount);

public enum PrintedLineKind
{
    Component,

    /// <summary>A part of the Solution component above it: Starting substance or water.</summary>
    Breakdown,

    /// <summary>«Итого»: the sum of the Weighed amounts.</summary>
    Total,
}
