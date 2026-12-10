using NaftifineCalculator.Core;

namespace NaftifineCalculator.Tests;

public class WeighingSheetPrintingTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static CalculationModel NewModel() =>
        new(new InMemoryCatalogStore(InitialCatalog.Components), Today);

    /// <summary>Series 301226: 100 g, chitosan 4 %, acid by chitosan, water to 100 %.</summary>
    private static CalculationModel Series301226()
    {
        var model = NewModel();
        model.SetSeriesNumber("301226");
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "4");
        return model;
    }

    [Fact]
    public void A_complete_calculation_can_be_printed()
    {
        Assert.True(Series301226().Sheet.CanPrint);
    }

    [Fact]
    public void Without_a_series_mass_the_sheet_cannot_be_printed()
    {
        var model = Series301226();
        model.SetSeriesMass("");

        Assert.False(model.Sheet.CanPrint);
    }

    [Fact]
    public void A_negative_balance_prevents_printing()
    {
        var model = Series301226();
        model.AddComponent("ДМСО");
        model.SetShare("ДМСО", "90");

        Assert.False(model.Sheet.CanPrint);
    }

    [Fact]
    public void A_missing_acid_ratio_prevents_printing()
    {
        var store = new InMemoryCatalogStore(
            InitialCatalog.Components.Select(c => c.Name == "Хитозан" ? c with { AcidRatio = null } : c));
        var model = new CalculationModel(store, Today);
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");

        Assert.False(model.Sheet.CanPrint);
    }

    [Fact]
    public void A_warning_that_shares_do_not_add_up_to_100_percent_alone_still_allows_printing()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.SetShare("ДМСО", "5");

        Assert.Contains(model.Sheet.Issues, i => i.Kind == IssueKind.SharesNotHundred);
        Assert.True(model.Sheet.CanPrint);
    }

    [Fact]
    public void An_empty_composition_has_nothing_to_print()
    {
        var model = NewModel();
        model.SetSeriesNumber("301226");
        model.SetSeriesMass("100");

        Assert.False(model.Sheet.CanPrint);
    }

    [Fact]
    public void The_printed_sheet_is_headed_by_the_series_number_date_and_series_mass()
    {
        var printed = PrintedWeighingSheet.From(Series301226().Sheet);

        Assert.Equal("Лист навесок", printed.Title);
        Assert.Equal(["Серия № 301226", "Дата: 10.12.2026", "Масса серии: 100,00 г"], printed.Header);
    }

    [Fact]
    public void The_printed_table_lists_components_in_order_of_addition_with_breakdown_lines_and_a_total()
    {
        var model = Series301226();
        model.MoveUp("Вода очищенная");

        var printed = PrintedWeighingSheet.From(model.Sheet);

        Assert.Equal(["№", "Компонент", "Доля, %", "Навеска, г"], printed.ColumnHeaders);
        Assert.Equal(
            [
                new PrintedLine(PrintedLineKind.Component, "1", "Хитозан", "4", "", "4,00"),
                new PrintedLine(PrintedLineKind.Component, "2", "Вода очищенная", "73,08", "до 100 %", "73,08"),
                new PrintedLine(PrintedLineKind.Component, "3", "HCl, 5-% раствор", "22,92", "по хитозану", "22,92"),
                new PrintedLine(PrintedLineKind.Breakdown, "", "в т. ч. HCl 36 %", "", "", "3,18"),
                new PrintedLine(PrintedLineKind.Breakdown, "", "в т. ч. Вода", "", "", "19,74"),
                new PrintedLine(PrintedLineKind.Total, "", "Итого", "", "", "100,00"),
            ],
            printed.Lines);
    }

    [Fact]
    public void Shares_are_printed_as_the_window_shows_them_and_breakdown_parts_as_rounded_grams()
    {
        var model = NewModel();
        model.SetSeriesMass("130");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "2,5"); // 3.25 g → acid 18.62 g, Share 14.3230…%

        var lines = PrintedWeighingSheet.From(model.Sheet).Lines;

        Assert.Equal(["2,5", "14,3231", "", "", "83,1769", ""], lines.Select(l => l.Share));
        Assert.Equal(["3,25", "18,62", "2,59", "16,03", "108,13", "130,00"], lines.Select(l => l.WeighedAmount));
    }
}
