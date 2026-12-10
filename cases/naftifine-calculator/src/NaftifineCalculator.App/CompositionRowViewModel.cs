using System.Windows.Input;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

/// <summary>One row of the Composition grid. It lives as long as its Component stays in the Composition,
/// so the Share box keeps focus and caret while the model recalculates.</summary>
public sealed class CompositionRowViewModel : ObservableObject
{
    private readonly CalculationModel _model;
    private WeighingSheetRow _row;
    private string _enteredShareText = "";
    private bool _hasError;

    public CompositionRowViewModel(CalculationModel model, WeighingSheetRow row)
    {
        _model = model;
        _row = row;
        MoveUpCommand = new RelayCommand(() => _model.MoveUp(Name));
        MoveDownCommand = new RelayCommand(() => _model.MoveDown(Name));
        RemoveCommand = new RelayCommand(() => _model.RemoveComponent(Name));
    }

    public string Name => _row.ComponentName;

    public int Number => _row.Number;

    public bool IsShareComputed => _row.ShareReason is not null;

    public string ShareReasonText => _row.ShareReason switch
    {
        ComputedShareReason.Balance => "до 100 %",
        ComputedShareReason.ByChitosan => "по хитозану",
        _ => "",
    };

    /// <summary>Starting substance and water under a Solution component; empty for other rows.</summary>
    public IReadOnlyList<BreakdownLineViewModel> Breakdown { get; private set; } = [];

    /// <summary>What the Share box shows: the user's own text, or the computed Share when it is locked.</summary>
    public string ShareText
    {
        get => IsShareComputed ? (_row.Share is { } s ? Format.Percent(s) : "") : _enteredShareText;
        set
        {
            if (IsShareComputed || _enteredShareText == value)
            {
                return;
            }

            _enteredShareText = value;
            _model.SetShare(Name, value);
        }
    }

    public bool IsBalance
    {
        get => _row.IsBalance;
        set
        {
            if (value == _row.IsBalance)
            {
                return;
            }

            if (value)
            {
                _model.SetBalance(Name);
            }
            else
            {
                _model.ClearBalance();
            }
        }
    }

    public string WeighedAmountText => _row.WeighedAmount is { } g ? Format.Grams(g) : "—";

    public bool HasError
    {
        get => _hasError;
        private set => SetField(ref _hasError, value);
    }

    public ICommand MoveUpCommand { get; }

    public ICommand MoveDownCommand { get; }

    public ICommand RemoveCommand { get; }

    public void Update(WeighingSheetRow row, bool hasError)
    {
        _row = row;
        HasError = hasError;
        OnPropertyChanged(nameof(Number));
        OnPropertyChanged(nameof(IsShareComputed));
        OnPropertyChanged(nameof(ShareReasonText));
        OnPropertyChanged(nameof(ShareText));
        OnPropertyChanged(nameof(IsBalance));
        OnPropertyChanged(nameof(WeighedAmountText));

        IReadOnlyList<BreakdownLineViewModel> breakdown =
            [.. row.Breakdown.Select(l => new BreakdownLineViewModel(l.Name, Format.Grams(l.WeighedAmount)))];
        if (!breakdown.SequenceEqual(Breakdown))
        {
            Breakdown = breakdown;
            OnPropertyChanged(nameof(Breakdown));
        }
    }
}

public sealed record BreakdownLineViewModel(string Name, string WeighedAmountText);
