using System.ComponentModel;

namespace NaftifineCalculator.Core;

/// <summary>
/// The state of one calculation (header and Composition) and every calculation rule.
/// Its operations mirror what the user does; its result is <see cref="Sheet"/>, from which
/// both the window and the printed Weighing sheet are built. It never shows dialogs.
/// Components are addressed by name: a Composition holds each Component at most once.
/// </summary>
public sealed class CalculationModel : INotifyPropertyChanged
{
    /// <summary>How the water part of a Solution component's breakdown is named.</summary>
    public const string WaterName = "Вода";

    private readonly ComponentCatalog _catalog;
    private readonly List<CompositionEntry> _composition = [];
    private CompositionEntry? _balance;

    // «задать долю вручную»: the acid is weighed by its own Share until the Composition is cleared,
    // the acid or the chitosan is removed, or an Acid ratio is set.
    private bool _acidShareManual;
    private DateOnly _date;
    private string _seriesNumber = "";
    private string _seriesMassText = "";

    public CalculationModel(ICatalogStore catalogStore, DateOnly today)
    {
        _catalog = new ComponentCatalog(catalogStore);
        _date = today;
        Sheet = Calculate();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>The current result. It is recalculated after every operation, and <see cref="PropertyChanged"/> announces it.</summary>
    public WeighingSheet Sheet { get; private set; }

    /// <summary>The Components the user can add, in catalog order.</summary>
    public IReadOnlyList<CatalogComponent> Catalog => _catalog.Components;

    public void SetSeriesNumber(string number)
    {
        _seriesNumber = number;
        Recalculate();
    }

    public void SetDate(DateOnly date)
    {
        _date = date;
        Recalculate();
    }

    public void SetSeriesMass(string text)
    {
        _seriesMassText = text;
        Recalculate();
    }

    /// <summary>
    /// Adds a Component to the end of the Composition. A name missing from the catalog is first saved
    /// there as a plain Component. «Вода очищенная» becomes the Balance component when no Component
    /// carries the mark yet.
    /// </summary>
    /// <exception cref="ArgumentException">The name is blank.</exception>
    /// <exception cref="CatalogFileException">The new Component could not be saved; nothing was added.</exception>
    public AddComponentResult AddComponent(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A Component name cannot be blank.", nameof(name));
        }

        if (FindEntry(name) is not null)
        {
            return AddComponentResult.AlreadyInComposition;
        }

        var result = AddComponentResult.Added;
        var component = _catalog.Find(name);
        if (component is null)
        {
            component = _catalog.Add(name);
            result = AddComponentResult.AddedToCatalog;
        }

        var entry = new CompositionEntry(component);
        _composition.Add(entry);
        if (_balance is null && ComponentCatalog.SameName(component.Name, InitialCatalog.PurifiedWater))
        {
            _balance = entry;
        }

        Recalculate();
        return result;
    }

    public void RemoveComponent(string componentName)
    {
        var entry = GetEntry(componentName);
        _composition.Remove(entry);
        if (_balance == entry)
        {
            _balance = null;
        }

        if (IsChitosanOrAcid(entry))
        {
            _acidShareManual = false;
        }

        Recalculate();
    }

    /// <summary>Moves the Component one place earlier in the order of addition; the first one stays put.</summary>
    public void MoveUp(string componentName) => Move(componentName, -1);

    /// <summary>Moves the Component one place later in the order of addition; the last one stays put.</summary>
    public void MoveDown(string componentName) => Move(componentName, +1);

    public void ClearComposition()
    {
        _composition.Clear();
        _balance = null;
        _acidShareManual = false;
        Recalculate();
    }

    /// <summary>Sets the Share text the user typed; blank counts as 0, a comma or a dot separates decimals.</summary>
    public void SetShare(string componentName, string text)
    {
        GetEntry(componentName).ShareText = text;
        Recalculate();
    }

    /// <summary>Makes the Component the Balance component, taking the mark off any other Component.</summary>
    public void SetBalance(string componentName)
    {
        _balance = GetEntry(componentName);
        Recalculate();
    }

    /// <summary>Takes the Balance mark off; every Share is then entered by hand.</summary>
    public void ClearBalance()
    {
        _balance = null;
        Recalculate();
    }

    /// <summary>Grams of «HCl, 5-% раствор» per 1 g of «Хитозан», from the catalog; null when none is set.</summary>
    public decimal? AcidRatio => _catalog.Find(InitialCatalog.Chitosan)?.AcidRatio;

    /// <summary>
    /// Sets the Acid ratio the user typed and saves it to the catalog at once.
    /// Returns false, changing nothing, when the text is not a number greater than zero.
    /// </summary>
    /// <exception cref="CatalogFileException">The ratio could not be saved; nothing changed.</exception>
    public bool SetAcidRatio(string text)
    {
        if (!NumberInput.TryParse(text, out var ratio) || ratio is not > 0)
        {
            return false;
        }

        var chitosan = _catalog.Find(InitialCatalog.Chitosan) ?? new CatalogComponent(InitialCatalog.Chitosan);
        _catalog.Put(chitosan with { AcidRatio = ratio });
        _acidShareManual = false;
        Recalculate();
        return true;
    }

    /// <summary>
    /// «задать долю вручную»: weighs «HCl, 5-% раствор» by its own Share instead of by chitosan, without
    /// an Acid ratio. Lasts until the Composition is cleared, the acid or the chitosan is removed,
    /// or an Acid ratio is set.
    /// </summary>
    public void SetAcidShareManually()
    {
        _acidShareManual = true;
        Recalculate();
    }

    private void Move(string componentName, int offset)
    {
        var entry = GetEntry(componentName);
        var index = _composition.IndexOf(entry);
        var target = index + offset;
        if (target < 0 || target >= _composition.Count)
        {
            return;
        }

        _composition.RemoveAt(index);
        _composition.Insert(target, entry);
        Recalculate();
    }

    private void Recalculate()
    {
        Sheet = Calculate();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Sheet)));
    }

    private CompositionEntry? FindEntry(string componentName) =>
        _composition.FirstOrDefault(e => ComponentCatalog.SameName(e.Name, componentName));

    private CompositionEntry GetEntry(string componentName) =>
        FindEntry(componentName)
        ?? throw new ArgumentException($"Component «{componentName}» is not in the composition.", nameof(componentName));

    private WeighingSheet Calculate()
    {
        var issues = new List<CalculationIssue>();
        decimal? mass = null;
        if (NumberInput.TryParse(_seriesMassText, out var parsedMass) && parsedMass > 0)
        {
            mass = parsedMass;
        }
        else
        {
            issues.Add(new(IssueSeverity.Error, IssueKind.InvalidSeriesMass, "Введите массу серии больше нуля."));
        }

        var (chitosan, acidByChitosan) = AcidByChitosan();

        // Pass 1: Components with an entered Share. An unreadable Share counts as 0 in the sums
        // but has no Share or Weighed amount of its own.
        var shares = new Dictionary<CompositionEntry, decimal?>();
        var weighedAmounts = new Dictionary<CompositionEntry, decimal?>();
        foreach (var entry in _composition.Where(e => e != _balance && e != acidByChitosan))
        {
            if (!NumberInput.TryParse(entry.ShareText, out var parsedShare) || parsedShare < 0)
            {
                issues.Add(new(IssueSeverity.Error, IssueKind.InvalidShare,
                    $"Доля «{entry.Name}» должна быть неотрицательным числом.", entry.Name));
                shares[entry] = null;
                weighedAmounts[entry] = null;
                continue;
            }

            var share = parsedShare ?? 0m;
            shares[entry] = share;
            weighedAmounts[entry] = mass is { } m ? Rounding.ToHundredthGram(m * share / 100m) : null;
        }

        if (acidByChitosan is not null)
        {
            // The acid follows the chitosan's rounded Weighed amount; its Share is derived from its own Weighed amount.
            var ratio = AcidRatio;
            decimal? acidWeighedAmount = weighedAmounts[chitosan!] is { } chitosanWeighedAmount && ratio is { } r
                ? Rounding.ToHundredthGram(chitosanWeighedAmount * r)
                : null;
            if (ratio is null)
            {
                issues.Add(new(IssueSeverity.Error, IssueKind.AcidRatioRequired,
                    $"Для «{InitialCatalog.Chitosan}» не задано соотношение кислоты: задайте его " +
                    $"или долю «{acidByChitosan.Name}» вручную.", acidByChitosan.Name));
            }

            weighedAmounts[acidByChitosan] = acidWeighedAmount;
            shares[acidByChitosan] = acidWeighedAmount is { } a && mass is { } m ? a / m * 100m : null;
        }

        var enteredShareSum = shares.Values.Sum() ?? 0m;
        if (_balance is not null)
        {
            // Pass 2: the Balance component takes what remains, which also absorbs the rounding remainder.
            var balanceShare = 100m - enteredShareSum;
            decimal? balanceWeighedAmount = mass is { } m ? m - (weighedAmounts.Values.Sum() ?? 0m) : null;
            shares[_balance] = balanceShare;
            weighedAmounts[_balance] = balanceWeighedAmount;
            if (balanceShare < 0)
            {
                issues.Add(new(IssueSeverity.Error, IssueKind.NegativeBalance,
                    $"Доли остальных компонентов больше 100 %: на «{_balance.Name}» ничего не остаётся.", _balance.Name));
            }
            else if (balanceWeighedAmount < 0)
            {
                // The Shares fit in 100 %, but each other Weighed amount is rounded to 0.01 g and together they exceed the Series mass.
                issues.Add(new(IssueSeverity.Error, IssueKind.NegativeBalance,
                    $"Навеска «{_balance.Name}» отрицательная: после округления до 0,01 г навески остальных компонентов " +
                    "в сумме больше массы серии. Немного уменьшите долю одного из них.",
                    _balance.Name));
            }
        }
        else if (_composition.Count > 0 && Format.RoundShare(enteredShareSum) != 100m)
        {
            // Compared at the precision Shares are shown with: an acid Share derived from its Weighed amount
            // is often a recurring fraction that typed Shares can never match exactly.
            issues.Add(new(IssueSeverity.Warning, IssueKind.SharesNotHundred,
                $"Сумма долей {Format.Share(enteredShareSum)} %, а не 100 %, и компонента «до 100 %» нет."));
        }

        var rows = _composition.Select((entry, index) => new WeighingSheetRow(
            index + 1,
            entry.Name,
            shares[entry],
            weighedAmounts[entry],
            entry == _balance ? ComputedShareReason.Balance
                : entry == acidByChitosan ? ComputedShareReason.ByChitosan
                : null,
            Breakdown(entry.Component, weighedAmounts[entry]))).ToList();

        decimal? total = mass is null ? null : rows.Sum(r => r.WeighedAmount);
        return new WeighingSheet(_seriesNumber, _date, mass, rows, total, issues);
    }

    /// <summary>
    /// The acid rule applies when the Composition holds both «Хитозан» and «HCl, 5-% раствор»
    /// («Хитозана гидрохлорид» does not count). Returns the chitosan and the acid entries when it does.
    /// The Balance mark takes precedence: with it on either of them, the rule would be circular and is off.
    /// A manual acid Share («задать долю вручную») also turns it off.
    /// </summary>
    private (CompositionEntry? Chitosan, CompositionEntry? Acid) AcidByChitosan()
    {
        var chitosan = FindEntry(InitialCatalog.Chitosan);
        var acid = FindEntry(InitialCatalog.HydrochloricAcid5);
        return chitosan is null || acid is null || _balance == chitosan || _balance == acid || _acidShareManual
            ? (null, null)
            : (chitosan, acid);
    }

    private static bool IsChitosanOrAcid(CompositionEntry entry) =>
        ComponentCatalog.SameName(entry.Name, InitialCatalog.Chitosan)
        || ComponentCatalog.SameName(entry.Name, InitialCatalog.HydrochloricAcid5);

    /// <summary>Starting substance = round(Weighed amount × solution % / starting substance %); water takes the rest.</summary>
    private static IReadOnlyList<BreakdownLine> Breakdown(CatalogComponent component, decimal? weighedAmount)
    {
        if (component.Solution is not { } solution || weighedAmount is not { } solutionWeighedAmount)
        {
            return [];
        }

        var starting = Rounding.ToHundredthGram(
            solutionWeighedAmount * solution.Concentration / solution.StartingSubstanceConcentration);
        return
        [
            new(BreakdownPart.StartingSubstance, solution.StartingSubstanceName, starting),
            new(BreakdownPart.Water, WaterName, solutionWeighedAmount - starting),
        ];
    }

    private sealed class CompositionEntry(CatalogComponent component)
    {
        public CatalogComponent Component { get; } = component;

        public string Name => Component.Name;

        public string ShareText { get; set; } = "";
    }
}
