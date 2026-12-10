using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

/// <summary>The window's view of a <see cref="CalculationModel"/>. Every edit goes to the model;
/// every model change is mirrored back here.</summary>
public sealed class MainViewModel : ObservableObject
{
    private readonly CalculationModel _model;
    private string _seriesNumber = "";
    private string _seriesMassText = "";
    private string _newComponentText = "";
    private string _addMessage = "";
    private bool _acidRatioWasRequired;

    public MainViewModel(CalculationModel model)
    {
        _model = model;
        AddComponentCommand = new RelayCommand(AddComponent);
        ClearCompositionCommand = new RelayCommand(ClearComposition);
        ChangeAcidRatioCommand = new RelayCommand(
            () => AcidRatioDialogRequested?.Invoke(this, _model.Sheet.AcidRatioRequired));
        _model.PropertyChanged += OnModelChanged;
        Refresh();
    }

    public string SeriesNumber
    {
        get => _seriesNumber;
        set
        {
            if (SetField(ref _seriesNumber, value))
            {
                _model.SetSeriesNumber(value);
            }
        }
    }

    public DateTime? Date
    {
        get => _model.Sheet.Date.ToDateTime(TimeOnly.MinValue);
        set
        {
            if (value is { } date)
            {
                _model.SetDate(DateOnly.FromDateTime(date));
            }
            else
            {
                // A cleared date picker falls back to the date the model still holds.
                OnPropertyChanged();
            }
        }
    }

    public string SeriesMassText
    {
        get => _seriesMassText;
        set
        {
            if (SetField(ref _seriesMassText, value))
            {
                _model.SetSeriesMass(value);
            }
        }
    }

    /// <summary>
    /// Asks the window for the Acid ratio dialog. The argument is true when the ratio is required,
    /// and the dialog then also offers «задать долю вручную».
    /// </summary>
    public event EventHandler<bool>? AcidRatioDialogRequested;

    /// <summary>Catalog names offered for adding; it grows when a new Component is entered.</summary>
    public ObservableCollection<string> CatalogNames { get; } = [];

    /// <summary>The Acid ratio as shown next to «Изменить…».</summary>
    public string AcidRatioText => _model.AcidRatio is { } ratio ? $"{Format.AcidRatio(ratio)} г/г" : "не задано";

    /// <summary>The Acid ratio as the dialog's box starts with; empty when none is set.</summary>
    public string AcidRatioInputText => _model.AcidRatio is { } ratio ? Format.AcidRatio(ratio) : "";

    public ICommand ChangeAcidRatioCommand { get; }

    /// <summary>Saves the Acid ratio the user typed; false when it is not a positive number.</summary>
    public bool SetAcidRatio(string text) => _model.SetAcidRatio(text);

    public void SetAcidShareManually() => _model.SetAcidShareManually();

    public string NewComponentText
    {
        get => _newComponentText;
        set
        {
            if (SetField(ref _newComponentText, value))
            {
                AddMessage = "";
            }
        }
    }

    /// <summary>Why the last «Добавить» did nothing; empty when it worked.</summary>
    public string AddMessage
    {
        get => _addMessage;
        private set => SetField(ref _addMessage, value);
    }

    public ObservableCollection<CompositionRowViewModel> Rows { get; } = [];

    public string TotalText => Format.GramsOrDash(_model.Sheet.Total);

    /// <summary>The print button is enabled: the Composition is not empty and has no errors.</summary>
    public bool CanPrint => _model.Sheet.CanPrint;

    /// <summary>The text of the Weighing sheet for the current calculation.</summary>
    public PrintedWeighingSheet PrintedSheet => PrintedWeighingSheet.From(_model.Sheet);

    public ObservableCollection<IssueViewModel> Issues { get; } = [];

    public ICommand AddComponentCommand { get; }

    public ICommand ClearCompositionCommand { get; }

    private void AddComponent()
    {
        var name = NewComponentText.Trim();
        if (name.Length == 0)
        {
            AddMessage = "Выберите компонент из списка.";
            return;
        }

        var result = _model.AddComponent(name);
        if (result != AddComponentResult.AlreadyInComposition)
        {
            NewComponentText = "";
        }

        AddMessage = result switch
        {
            AddComponentResult.AlreadyInComposition => $"«{name}» уже есть в составе.",
            AddComponentResult.AddedToCatalog => $"«{name}» добавлен в справочник.",
            _ => "",
        };
    }

    private void ClearComposition()
    {
        _model.ClearComposition();
        AddMessage = "";
    }

    private void OnModelChanged(object? sender, PropertyChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        var sheet = _model.Sheet;
        var rowsWithErrors = sheet.Issues
            .Where(i => i.Severity == IssueSeverity.Error && i.ComponentName is not null)
            .Select(i => i.ComponentName!)
            .ToHashSet(ComponentCatalog.NameComparer);

        SyncRows(sheet.Rows, rowsWithErrors);

        Issues.Clear();
        foreach (var issue in sheet.Issues)
        {
            Issues.Add(new IssueViewModel(issue.Message, issue.Severity == IssueSeverity.Error));
        }

        OnPropertyChanged(nameof(Date));
        OnPropertyChanged(nameof(TotalText));
        OnPropertyChanged(nameof(CanPrint));

        foreach (var component in _model.Catalog.Where(c => !CatalogNames.Contains(c.Name, ComponentCatalog.NameComparer)))
        {
            CatalogNames.Add(component.Name);
        }

        OnPropertyChanged(nameof(AcidRatioText));

        // Ask once each time the ratio becomes required; «Изменить…» reopens the dialog after a cancel.
        if (sheet.AcidRatioRequired && !_acidRatioWasRequired)
        {
            AcidRatioDialogRequested?.Invoke(this, true);
        }

        _acidRatioWasRequired = sheet.AcidRatioRequired;
    }

    /// <summary>Updates row view models in place, so a Share box being typed in is never replaced.</summary>
    private void SyncRows(IReadOnlyList<WeighingSheetRow> sheetRows, HashSet<string> rowsWithErrors)
    {
        var existing = Rows.ToDictionary(r => r.Name, ComponentCatalog.NameComparer);
        for (var i = Rows.Count - 1; i >= 0; i--)
        {
            if (!sheetRows.Any(r => ComponentCatalog.NameComparer.Equals(r.ComponentName, Rows[i].Name)))
            {
                Rows.RemoveAt(i);
            }
        }

        for (var index = 0; index < sheetRows.Count; index++)
        {
            var sheetRow = sheetRows[index];
            if (!existing.TryGetValue(sheetRow.ComponentName, out var row))
            {
                row = new CompositionRowViewModel(_model, sheetRow);
                Rows.Insert(index, row);
            }
            else
            {
                var current = Rows.IndexOf(row);
                if (current != index)
                {
                    Rows.Move(current, index);
                }
            }

            row.Update(sheetRow, rowsWithErrors.Contains(sheetRow.ComponentName));
        }
    }
}

public sealed record IssueViewModel(string Message, bool IsError);
