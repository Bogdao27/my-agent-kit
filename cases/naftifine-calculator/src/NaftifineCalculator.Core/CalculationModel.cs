namespace NaftifineCalculator.Core;

public sealed class CalculationModel
{
    private readonly List<CompositionEntry> _composition = [];
    private DateOnly _date;
    private string _seriesNumber = "";
    private string _seriesMassText = "";

    private readonly ComponentCatalog _catalog;

    public CalculationModel(ICatalogStore catalogStore, DateOnly today)
    {
        _catalog = new ComponentCatalog(catalogStore);
        _date = today;
        Sheet = Calculate();
    }

    public WeighingSheet Sheet { get; private set; }

    /// <summary>The Components the user can add, in catalog order.</summary>
    public IReadOnlyList<CatalogComponent> Catalog => _catalog.Components;

    public void SetSeriesNumber(string number)
    {
        _seriesNumber = number;
        Sheet = Calculate();
    }

    public void SetDate(DateOnly date)
    {
        _date = date;
        Sheet = Calculate();
    }

    public void SetSeriesMass(string text)
    {
        _seriesMassText = text;
        Sheet = Calculate();
    }

    public AddComponentResult AddComponent(string name)
    {
        var component = _catalog.Find(name);
        if (component is null)
        {
            return AddComponentResult.NotInCatalog;
        }

        if (FindEntry(component.Name) is not null)
        {
            return AddComponentResult.AlreadyInComposition;
        }

        _composition.Add(new CompositionEntry(component));
        Sheet = Calculate();
        return AddComponentResult.Added;
    }

    public void RemoveComponent(string componentName)
    {
        _composition.Remove(GetEntry(componentName));
        Sheet = Calculate();
    }

    /// <summary>Moves the Component one place earlier in the order of addition; the first one stays put.</summary>
    public void MoveUp(string componentName) => Move(componentName, -1);

    /// <summary>Moves the Component one place later in the order of addition; the last one stays put.</summary>
    public void MoveDown(string componentName) => Move(componentName, +1);

    public void ClearComposition()
    {
        _composition.Clear();
        Sheet = Calculate();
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
        Sheet = Calculate();
    }

    public void SetShare(string componentName, string text)
    {
        GetEntry(componentName).ShareText = text;
        Sheet = Calculate();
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

        var rows = _composition.Select((entry, index) =>
        {
            NumberInput.TryParse(entry.ShareText, out var parsedShare);
            var share = parsedShare ?? 0m;
            decimal? amount = mass is { } m ? Rounding.ToHundredthGram(m * share / 100m) : null;
            return new WeighingSheetRow(index + 1, entry.Name, share, amount);
        }).ToList();

        decimal? total = mass is null ? null : rows.Sum(r => r.WeighedAmount);
        return new WeighingSheet(_seriesNumber, _date, mass, rows, total, issues);
    }

    private sealed class CompositionEntry(CatalogComponent component)
    {
        public CatalogComponent Component { get; } = component;

        public string Name => Component.Name;

        public string ShareText { get; set; } = "";
    }
}
