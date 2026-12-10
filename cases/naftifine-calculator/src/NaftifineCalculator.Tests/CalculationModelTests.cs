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
    public void The_component_name_comparer_ignores_case_and_surrounding_spaces_so_the_window_matches_rows_the_same_way()
    {
        var comparer = ComponentCatalog.NameComparer;

        Assert.True(comparer.Equals("  гпмц к200м ", "ГПМЦ К200М"));
        Assert.Equal(comparer.GetHashCode("  гпмц к200м "), comparer.GetHashCode("ГПМЦ К200М"));
        Assert.False(comparer.Equals("ГПМЦ 4000", "ГПМЦ К200М"));
    }

    [Fact]
    public void A_name_missing_from_the_catalog_joins_the_composition_and_is_saved_to_the_catalog_as_a_plain_component()
    {
        var store = new InMemoryCatalogStore(InitialCatalog.Components);
        var model = new CalculationModel(store, Today);
        model.SetSeriesMass("100");

        Assert.Equal(AddComponentResult.AddedToCatalog, model.AddComponent("  Карбомер "));
        model.SetShare("Карбомер", "1");

        Assert.Equal((1, "Карбомер", 1.00m), model.Sheet.Rows.Select(r => (r.Number, r.ComponentName, r.WeighedAmount)).Single());
        Assert.Contains(model.Catalog, c => c.Name == "Карбомер");
        Assert.Equal(new CatalogComponent("Карбомер"), store.Load()[^1]);
        Assert.Equal(17, store.Load().Count);
        Assert.Contains(new CalculationModel(store, Today).Catalog, c => c.Name == "Карбомер");
    }

    [Fact]
    public void A_component_added_to_the_catalog_is_found_by_name_afterwards()
    {
        var store = new InMemoryCatalogStore(InitialCatalog.Components);
        var model = new CalculationModel(store, Today);
        model.AddComponent("Карбомер");
        model.RemoveComponent("Карбомер");

        Assert.Equal(AddComponentResult.Added, model.AddComponent("карбомер"));
        Assert.Equal(17, store.Load().Count);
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

    [Fact]
    public void Purified_water_becomes_the_balance_component_and_takes_what_remains_to_100_percent()
    {
        var model = NewModel();
        model.SetSeriesMass("200");
        model.AddComponent("ДМСО");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "15");

        var water = model.Sheet.Rows.Single(r => r.ComponentName == "Вода очищенная");

        Assert.Equal(ComputedShareReason.Balance, water.ShareReason);
        Assert.Equal(85m, water.Share);
        Assert.Equal(170.00m, water.WeighedAmount);
        Assert.Null(model.Sheet.Rows.Single(r => r.ComponentName == "ДМСО").ShareReason);
    }

    [Fact]
    public void The_balance_component_absorbs_rounding_so_weighed_amounts_add_up_to_the_series_mass()
    {
        var model = NewModel();
        model.SetSeriesMass("130");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.AddComponent("Глицерин");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "3,333");     // 4.3329 g → 4.33
        model.SetShare("Мочевина", "3,333"); // 4.33
        model.SetShare("Глицерин", "3,333"); // 4.33

        var sheet = model.Sheet;

        // 90.001 % of 130 g would round to 117.00 g; the remainder makes it 117.01 g.
        Assert.Equal([4.33m, 4.33m, 4.33m, 117.01m], sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Equal(90.001m, sheet.Rows[3].Share);
        Assert.Equal(130.00m, sheet.Total);
    }

    [Theory]
    [InlineData("Вода очищенная")]
    [InlineData("ДМСО")]
    public void A_share_entered_for_the_balance_component_is_ignored(string firstAdded)
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent(firstAdded);
        model.AddComponent(firstAdded == "ДМСО" ? "Вода очищенная" : "ДМСО");
        model.SetShare("Вода очищенная", "50");
        model.SetShare("ДМСО", "10");

        var water = model.Sheet.Rows.Single(r => r.ComponentName == "Вода очищенная");

        Assert.Equal(90m, water.Share);
        Assert.Equal(90.00m, water.WeighedAmount);
    }

    [Fact]
    public void Purified_water_is_not_marked_when_another_component_already_is()
    {
        var model = NewModel();
        model.AddComponent("ГПМЦ 4000");
        model.SetBalance("ГПМЦ 4000");

        model.AddComponent("Вода очищенная");

        Assert.Equal(["ГПМЦ 4000"], model.Sheet.Rows.Where(r => r.IsBalance).Select(r => r.ComponentName));
    }

    [Fact]
    public void The_balance_mark_moves_to_another_component_and_stays_on_one_component_only()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Вода очищенная");
        model.AddComponent("ГПМЦ 4000");
        model.SetShare("Вода очищенная", "97");

        model.SetBalance("ГПМЦ 4000");

        var sheet = model.Sheet;
        Assert.Equal(["ГПМЦ 4000"], sheet.Rows.Where(r => r.IsBalance).Select(r => r.ComponentName));
        Assert.Equal([97.00m, 3.00m], sheet.Rows.Select(r => r.WeighedAmount));
    }

    [Fact]
    public void Without_the_balance_mark_every_share_is_entered_by_hand()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Вода очищенная");
        model.AddComponent("ДМСО");
        model.SetShare("Вода очищенная", "80");
        model.SetShare("ДМСО", "20");

        model.ClearBalance();

        var sheet = model.Sheet;
        Assert.DoesNotContain(sheet.Rows, r => r.IsBalance || r.ShareReason is not null);
        Assert.Equal([80.00m, 20.00m], sheet.Rows.Select(r => r.WeighedAmount));
    }

    [Fact]
    public void Removing_the_balance_component_lets_purified_water_take_the_mark_again()
    {
        var model = NewModel();
        model.AddComponent("ГПМЦ 4000");
        model.SetBalance("ГПМЦ 4000");
        model.RemoveComponent("ГПМЦ 4000");

        model.AddComponent("Вода очищенная");

        Assert.True(model.Sheet.Rows.Single().IsBalance);
    }

    [Fact]
    public void Shares_over_100_percent_leave_a_negative_balance_and_that_is_an_error()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "60");
        model.SetShare("Мочевина", "45");

        var sheet = model.Sheet;

        var issue = Assert.Single(sheet.Issues);
        Assert.Equal((IssueSeverity.Error, IssueKind.NegativeBalance, "Вода очищенная"),
            (issue.Severity, issue.Kind, issue.ComponentName));
        Assert.Equal(-5m, sheet.Rows[2].Share);
        Assert.Contains("больше 100 %", issue.Message);
        Assert.True(sheet.HasErrors);
    }

    [Fact]
    public void Rounding_alone_can_leave_a_negative_balance_and_the_message_says_so()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "50,005");
        model.SetShare("Мочевина", "49,995");

        var sheet = model.Sheet;

        // 50,005 % → 50,01 g and 49,995 % → 50,00 g: the Shares add up to 100 %, the Weighed amounts to 100,01 g.
        Assert.Equal((0m, -0.01m), (sheet.Rows[2].Share!.Value, sheet.Rows[2].WeighedAmount!.Value));
        var issue = Assert.Single(sheet.Issues);
        Assert.Equal((IssueSeverity.Error, IssueKind.NegativeBalance, "Вода очищенная"),
            (issue.Severity, issue.Kind, issue.ComponentName));
        Assert.DoesNotContain("больше 100 %", issue.Message);
        Assert.Contains("Навеска «Вода очищенная» отрицательная", issue.Message);
        Assert.Contains("округлени", issue.Message);
    }

    [Fact]
    public void Shares_of_exactly_100_percent_leave_a_zero_balance_without_issues()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "100");

        Assert.Empty(model.Sheet.Issues);
        Assert.Equal(0.00m, model.Sheet.Rows[1].WeighedAmount);
    }

    [Fact]
    public void Without_a_balance_component_shares_not_adding_up_to_100_percent_give_a_warning()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.SetShare("ДМСО", "60");
        model.SetShare("Мочевина", "30");

        var sheet = model.Sheet;

        var issue = Assert.Single(sheet.Issues);
        Assert.Equal((IssueSeverity.Warning, IssueKind.SharesNotHundred), (issue.Severity, issue.Kind));
        Assert.Contains("90", issue.Message);
        Assert.False(sheet.HasErrors);
        Assert.Equal([60.00m, 30.00m], sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Equal(90.00m, sheet.Total);
    }

    [Fact]
    public void Without_a_balance_component_shares_adding_up_to_100_percent_give_no_warning()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Мочевина");
        model.SetShare("ДМСО", "60,5");
        model.SetShare("Мочевина", "39.5");

        Assert.Empty(model.Sheet.Issues);
    }

    [Fact]
    public void An_empty_composition_gives_no_share_warning()
    {
        var model = NewModel();
        model.SetSeriesMass("100");

        Assert.Empty(model.Sheet.Issues);
    }

    [Theory]
    [InlineData("пять")]
    [InlineData("-5")]
    public void A_share_that_is_not_a_non_negative_number_is_an_error(string shareText)
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", shareText);

        var issue = Assert.Single(model.Sheet.Issues);
        Assert.Equal((IssueSeverity.Error, IssueKind.InvalidShare, "ДМСО"),
            (issue.Severity, issue.Kind, issue.ComponentName));
    }

    [Fact]
    public void Every_change_announces_a_recalculated_sheet()
    {
        var model = NewModel();
        var announced = new List<WeighingSheet>();
        model.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(CalculationModel.Sheet))
            {
                announced.Add(model.Sheet);
            }
        };

        model.SetSeriesMass("100");
        model.AddComponent("ДМСО");
        model.AddComponent("Вода очищенная");
        model.SetShare("ДМСО", "10");
        model.MoveUp("Вода очищенная");

        Assert.Equal(5, announced.Count);
        Assert.Equal([90.00m, 10.00m], announced[^1].Rows.Select(r => r.WeighedAmount));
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

    [Theory]
    [InlineData("HCl, 5-% раствор", "100", "22,92", "HCl 36 %", "3.18", "19.74")]  // 22.92 × 5 / 36 = 3.1833
    [InlineData("HCl, 5-% раствор", "100", "1,23", "HCl 36 %", "0.17", "1.06")]    // 0.1708 → 0.17
    [InlineData("HCl, 5-% раствор", "100", "0,36", "HCl 36 %", "0.05", "0.31")]    // exactly 0.05
    [InlineData("NaOH, 10-% раствор", "200", "2,5", "NaOH 100 %", "0.50", "4.50")]
    [InlineData("NaOH, 10-% раствор", "130", "1,27", "NaOH 100 %", "0.17", "1.48")] // 1.651 g → 1.65 g; 0.165 → 0.17
    public void A_solution_is_broken_down_into_its_starting_substance_and_water_that_add_up_to_its_weighed_amount(
        string solution, string massText, string shareText, string startingSubstance, string expectedStarting, string expectedWater)
    {
        var model = NewModel();
        model.SetSeriesMass(massText);
        model.AddComponent(solution);
        model.SetShare(solution, shareText);

        var row = model.Sheet.Rows.Single();

        Assert.Equal(
            [(BreakdownPart.StartingSubstance, startingSubstance, decimal.Parse(expectedStarting, CultureInfo.InvariantCulture)),
             (BreakdownPart.Water, "Вода", decimal.Parse(expectedWater, CultureInfo.InvariantCulture))],
            row.Breakdown.Select(l => (l.Part, l.Name, l.WeighedAmount)));
        Assert.Equal(row.WeighedAmount, row.Breakdown.Sum(l => l.WeighedAmount));
    }

    [Fact]
    public void Plain_components_and_solutions_without_a_weighed_amount_have_no_breakdown()
    {
        var model = NewModel();
        model.AddComponent("ДМСО");
        model.AddComponent("HCl, 5-% раствор");
        model.SetShare("HCl, 5-% раствор", "5");

        Assert.All(model.Sheet.Rows, r => Assert.Empty(r.Breakdown));
    }

    [Fact]
    public void Series_301226_chitosan_4_g_takes_22_92_g_of_acid_made_of_3_18_g_hcl_36_and_19_74_g_water()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "4");

        var sheet = model.Sheet;
        var acid = sheet.Rows[1];

        Assert.Equal((ComputedShareReason.ByChitosan, 22.92m, 22.92m), (acid.ShareReason!.Value, acid.Share!.Value, acid.WeighedAmount!.Value));
        Assert.Equal([3.18m, 19.74m], acid.Breakdown.Select(l => l.WeighedAmount));
        Assert.Equal((73.08m, 73.08m), (sheet.Rows[2].Share!.Value, sheet.Rows[2].WeighedAmount!.Value));
        Assert.Equal(100.00m, sheet.Total);
        Assert.Empty(sheet.Issues);
        Assert.False(sheet.AcidRatioRequired);
    }

    [Fact]
    public void Acid_by_chitosan_follows_the_rounded_chitosan_amount_and_its_share_is_shown_from_its_amount()
    {
        var model = NewModel();
        model.SetSeriesMass("130");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Хитозан");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "2,5");   // 3.25 g
        model.SetShare("HCl, 5-% раствор", "1"); // ignored: the acid follows the chitosan

        var sheet = model.Sheet;

        // 3.25 × 5.73 = 18.6225 → 18.62 g; its Share is 18.62 / 130 × 100.
        Assert.Equal([18.62m, 3.25m, 108.13m], sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Equal(18.62m / 130m * 100m, sheet.Rows[0].Share);
        Assert.Equal(100m - 2.5m - 18.62m / 130m * 100m, sheet.Rows[2].Share);
        Assert.Equal(130.00m, sheet.Total);
    }

    private static InMemoryCatalogStore StoreWithoutAcidRatio() =>
        new(InitialCatalog.Components.Select(c => c.Name == "Хитозан" ? c with { AcidRatio = null } : c));

    private static CalculationModel ChitosanAndAcidModel(ICatalogStore store)
    {
        var model = new CalculationModel(store, Today);
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "4");
        return model;
    }

    [Fact]
    public void Without_an_acid_ratio_the_sheet_requires_one_and_the_acid_has_no_weighed_amount()
    {
        var model = ChitosanAndAcidModel(StoreWithoutAcidRatio());

        var sheet = model.Sheet;
        var acid = sheet.Rows[1];

        Assert.True(sheet.AcidRatioRequired);
        Assert.True(sheet.HasErrors);
        var issue = Assert.Single(sheet.Issues);
        Assert.Equal((IssueSeverity.Error, IssueKind.AcidRatioRequired, "HCl, 5-% раствор"), (issue.Severity, issue.Kind, issue.ComponentName));
        Assert.Equal((ComputedShareReason.ByChitosan, null, null), (acid.ShareReason!.Value, acid.Share, acid.WeighedAmount));
        Assert.Null(model.AcidRatio);
    }

    [Fact]
    public void A_ratio_entered_when_required_is_saved_to_the_catalog_and_the_acid_is_weighed_at_once()
    {
        var store = StoreWithoutAcidRatio();
        var model = ChitosanAndAcidModel(store);

        Assert.True(model.SetAcidRatio(" 5,73 "));

        Assert.False(model.Sheet.AcidRatioRequired);
        Assert.Empty(model.Sheet.Issues);
        Assert.Equal([4.00m, 22.92m, 73.08m], model.Sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Equal(5.73m, model.AcidRatio);
        Assert.Equal(5.73m, store.Load().Single(c => c.Name == "Хитозан").AcidRatio);
        Assert.Equal(16, store.Load().Count);
    }

    [Fact]
    public void Changing_the_ratio_saves_it_and_recalculates_the_acid()
    {
        var store = new InMemoryCatalogStore(InitialCatalog.Components);
        var model = ChitosanAndAcidModel(store);

        Assert.True(model.SetAcidRatio("6"));

        Assert.Equal(24.00m, model.Sheet.Rows[1].WeighedAmount);
        Assert.Equal(6m, new CalculationModel(store, Today).AcidRatio);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("пять")]
    public void A_ratio_that_is_not_a_positive_number_is_refused_and_nothing_changes(string text)
    {
        var store = new InMemoryCatalogStore(InitialCatalog.Components);
        var model = ChitosanAndAcidModel(store);

        Assert.False(model.SetAcidRatio(text));

        Assert.Equal(22.92m, model.Sheet.Rows[1].WeighedAmount);
        Assert.Equal(5.73m, store.Load().Single(c => c.Name == "Хитозан").AcidRatio);
    }

    [Fact]
    public void A_manual_acid_share_weighs_the_acid_like_any_component_and_lasts_through_further_edits()
    {
        var store = StoreWithoutAcidRatio();
        var model = ChitosanAndAcidModel(store);
        model.SetShare("HCl, 5-% раствор", "20");

        model.SetAcidShareManually();
        model.SetSeriesMass("200");

        var acid = model.Sheet.Rows[1];
        Assert.Equal(((ComputedShareReason?)null, 20m, 40.00m), (acid.ShareReason, acid.Share, acid.WeighedAmount));
        Assert.False(model.Sheet.AcidRatioRequired);
        Assert.Empty(model.Sheet.Issues);
        Assert.Equal([8.00m, 40.00m, 152.00m], model.Sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Null(store.Load().Single(c => c.Name == "Хитозан").AcidRatio);
    }

    public static TheoryData<Action<CalculationModel>> WaysToEndTheCalculationOfTheAcid => new()
    {
        m => m.ClearComposition(),
        m => m.RemoveComponent("HCl, 5-% раствор"),
        m => m.RemoveComponent("Хитозан"),
    };

    [Theory]
    [MemberData(nameof(WaysToEndTheCalculationOfTheAcid))]
    public void A_manual_acid_share_ends_when_the_composition_is_cleared_or_the_acid_or_chitosan_is_removed(
        Action<CalculationModel> end)
    {
        var model = ChitosanAndAcidModel(StoreWithoutAcidRatio());
        model.SetAcidShareManually();

        end(model);
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");

        Assert.True(model.Sheet.AcidRatioRequired);
        Assert.Equal(ComputedShareReason.ByChitosan, model.Sheet.Rows.Single(r => r.ComponentName == "HCl, 5-% раствор").ShareReason);
    }

    [Fact]
    public void Setting_a_ratio_after_a_manual_acid_share_weighs_the_acid_by_chitosan_again()
    {
        var model = ChitosanAndAcidModel(StoreWithoutAcidRatio());
        model.SetAcidShareManually();

        model.SetAcidRatio("5,73");

        Assert.Equal((ComputedShareReason.ByChitosan, 22.92m), (model.Sheet.Rows[1].ShareReason!.Value, model.Sheet.Rows[1].WeighedAmount!.Value));
    }

    [Fact]
    public void Chitosan_hydrochloride_does_not_bring_in_the_acid_rule()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозана гидрохлорид");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозана гидрохлорид", "4");
        model.SetShare("HCl, 5-% раствор", "2");

        var acid = model.Sheet.Rows[1];

        Assert.Equal((null, 2m, 2.00m), (acid.ShareReason, acid.Share, acid.WeighedAmount));
    }

    [Fact]
    public void Chitosan_without_acid_adds_nothing_and_warns_of_nothing()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("Вода очищенная");
        model.SetShare("Хитозан", "4");

        Assert.Equal([4.00m, 96.00m], model.Sheet.Rows.Select(r => r.WeighedAmount));
        Assert.Empty(model.Sheet.Issues);
    }

    [Fact]
    public void Acid_without_chitosan_is_weighed_by_its_share()
    {
        var model = NewModel();
        model.SetSeriesMass("200");
        model.AddComponent("HCl, 5-% раствор");
        model.SetShare("HCl, 5-% раствор", "1,5");

        var acid = model.Sheet.Rows.Single();

        Assert.Equal((null, 3.00m), (acid.ShareReason, acid.WeighedAmount));
    }

    [Fact]
    public void Removing_the_chitosan_returns_the_acid_to_its_own_share()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.SetShare("Хитозан", "4");
        model.SetShare("HCl, 5-% раствор", "10");

        model.RemoveComponent("Хитозан");

        Assert.Equal((null, 10.00m), (model.Sheet.Rows.Single().ShareReason, model.Sheet.Rows.Single().WeighedAmount));
    }

    [Fact]
    public void The_balance_mark_on_the_acid_takes_precedence_over_the_acid_rule()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.SetShare("Хитозан", "4");

        model.SetBalance("HCl, 5-% раствор");

        var acid = model.Sheet.Rows[1];
        Assert.Equal((ComputedShareReason.Balance, 96m, 96.00m), (acid.ShareReason!.Value, acid.Share!.Value, acid.WeighedAmount!.Value));
        Assert.Empty(model.Sheet.Issues);
    }

    [Fact]
    public void The_balance_mark_on_the_chitosan_turns_the_acid_rule_off_and_the_acid_is_weighed_by_its_share()
    {
        var model = NewModel();
        model.SetSeriesMass("100");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.SetShare("HCl, 5-% раствор", "20");

        model.SetBalance("Хитозан");

        Assert.Equal(
            [(ComputedShareReason.Balance, 80.00m), ((ComputedShareReason?)null, 20.00m)],
            model.Sheet.Rows.Select(r => (r.ShareReason, r.WeighedAmount!.Value)));
    }

    [Fact]
    public void Without_a_balance_component_the_acid_share_counts_towards_100_percent_to_the_precision_shown()
    {
        var model = NewModel();
        model.SetSeriesMass("130");
        model.AddComponent("Хитозан");
        model.AddComponent("HCl, 5-% раствор");
        model.AddComponent("ДМСО");
        model.SetShare("Хитозан", "2,5");  // 3.25 g → acid 18.62 g = 14.3230769… %
        model.SetShare("ДМСО", "83,1769");

        Assert.Empty(model.Sheet.Issues);

        model.SetShare("ДМСО", "83");
        Assert.Equal(IssueKind.SharesNotHundred, Assert.Single(model.Sheet.Issues).Kind);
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
