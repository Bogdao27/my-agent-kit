using System.Globalization;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.Tests;

public class CalculationModelTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static CalculationModel NewModel() =>
        new(new InMemoryCatalogStore(InitialCatalog.Components), Today);

    [Fact]
    public void Starts_with_todays_date_and_an_empty_header_and_composition()
    {
        var sheet = NewModel().Sheet;

        Assert.Equal(Today, sheet.Date);
        Assert.Equal("", sheet.SeriesNumber);
        Assert.Null(sheet.SeriesMass);
        Assert.Empty(sheet.Rows);
    }

    [Fact]
    public void Series_number_and_date_set_by_the_user_head_the_sheet()
    {
        var model = NewModel();
        model.SetSeriesNumber("190926");
        model.SetDate(new DateOnly(2026, 12, 14));

        Assert.Equal("190926", model.Sheet.SeriesNumber);
        Assert.Equal(new DateOnly(2026, 12, 14), model.Sheet.Date);
    }

    [Fact]
    public void Offers_the_components_of_the_catalog_to_add()
    {
        var model = NewModel();

        Assert.Equal(16, model.Catalog.Count);
        Assert.Contains(model.Catalog, c => c.Name == "ГПМЦ К200М");
    }

    [Fact]
    public void The_same_component_cannot_be_added_twice()
    {
        var model = NewModel();

        Assert.Equal(AddComponentResult.Added, model.AddComponent("ДМСО"));
        Assert.Equal(AddComponentResult.AlreadyInComposition, model.AddComponent("ДМСО"));
        Assert.Equal(AddComponentResult.AlreadyInComposition, model.AddComponent(" дмсо "));

        Assert.Equal(["ДМСО"], model.Sheet.Rows.Select(r => r.ComponentName));
    }

    [Fact]
    public void A_name_is_matched_to_the_catalog_ignoring_case_and_surrounding_spaces()
    {
        var model = NewModel();

        model.AddComponent("  гпмц к200м ");

        Assert.Equal(["ГПМЦ К200М"], model.Sheet.Rows.Select(r => r.ComponentName));
    }

    [Fact]
    public void A_name_missing_from_the_catalog_is_not_added()
    {
        // Ticket 02 replaces this: a new name is added to the composition and saved to the catalog.
        var model = NewModel();

        Assert.Equal(AddComponentResult.NotInCatalog, model.AddComponent("Карбомер"));
        Assert.Empty(model.Sheet.Rows);
    }

    [Fact]
    public void Rows_are_numbered_in_order_of_addition()
    {
        var model = NewModel();
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");

        Assert.Equal([(1, "ДМСО"), (2, "Мочевина")], model.Sheet.Rows.Select(r => (r.Number, r.ComponentName)));
    }

    [Fact]
    public void Moving_a_component_up_or_down_changes_the_order_and_renumbers_rows()
    {
        var model = NewModel();
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.AddComponent("Глицерин");

        model.MoveUp("Глицерин");
        Assert.Equal(["ДМСО", "Глицерин", "Мочевина"], model.Sheet.Rows.Select(r => r.ComponentName));

        model.MoveDown("ДМСО");
        Assert.Equal(["Глицерин", "ДМСО", "Мочевина"], model.Sheet.Rows.Select(r => r.ComponentName));
        Assert.Equal([1, 2, 3], model.Sheet.Rows.Select(r => r.Number));
    }

    [Fact]
    public void Moving_the_first_component_up_or_the_last_down_changes_nothing()
    {
        var model = NewModel();
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");

        model.MoveUp("ДМСО");
        model.MoveDown("Мочевина");

        Assert.Equal(["ДМСО", "Мочевина"], model.Sheet.Rows.Select(r => r.ComponentName));
    }

    [Fact]
    public void A_removed_component_leaves_the_composition_and_the_rest_are_renumbered()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.SetShare("ДМСО", "10");
        model.SetShare("Мочевина", "5");

        model.RemoveComponent("ДМСО");

        var row = Assert.Single(model.Sheet.Rows);
        Assert.Equal((1, "Мочевина"), (row.Number, row.ComponentName));
        Assert.Equal(5.00m, model.Sheet.Total);
    }

    [Fact]
    public void Clearing_the_composition_removes_every_component_and_keeps_the_header()
    {
        var model = NewModel();
        model.SetSeriesNumber("190926");
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Вода очищенная");

        model.ClearComposition();

        Assert.Empty(model.Sheet.Rows);
        Assert.Equal("190926", model.Sheet.SeriesNumber);
        Assert.Equal(100m, model.Sheet.SeriesMass);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("сто")]
    public void Without_a_positive_series_mass_reports_an_error_and_no_weighed_amounts(string massText)
    {
        var model = NewModel();
        model.SetSeriesMass(massText);
        model.AddComponent("ДМСО");
        model.SetShare("ДМСО", "10");

        var sheet = model.Sheet;

        Assert.Contains(sheet.Issues, i => i.Kind == IssueKind.InvalidSeriesMass && i.Severity == IssueSeverity.Error);
        Assert.True(sheet.HasErrors);
        Assert.Null(sheet.Rows.Single().WeighedAmount);
        Assert.Null(sheet.Total);
    }

    [Theory]
    [InlineData("100", "12,345", "12.35")]
    [InlineData("100", "12.345", "12.35")]
    [InlineData("1", "0,5", "0.01")]
    [InlineData("130,5", "10", "13.05")]
    [InlineData("300", "2.5", "7.50")]
    public void Weighed_amount_is_series_mass_times_share_rounded_half_away_from_zero(
        string massText, string shareText, string expected)
    {
        var model = NewModel();
        model.SetSeriesMass(massText);
        model.AddComponent("ДМСО");
        model.SetShare("ДМСО", shareText);

        var row = model.Sheet.Rows.Single();

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), row.WeighedAmount);
        Assert.False(model.Sheet.HasErrors);
    }

    [Fact]
    public void An_empty_share_counts_as_zero_and_total_sums_the_weighed_amounts()
    {
        var model = NewModel();
        model.SetSeriesMass("200");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.AddComponent("Глицерин");
        model.SetShare("ДМСО", "5");
        model.SetShare("Глицерин", "2,5");

        var sheet = model.Sheet;

        Assert.Equal([10.00m, 0.00m, 5.00m], sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Equal([5m, 0m, 2.5m], sheet.Rows.Select(r => r.Share));
        Assert.Equal(15.00m, sheet.Total);
    }
}
