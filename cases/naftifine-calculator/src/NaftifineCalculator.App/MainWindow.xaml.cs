using System.Windows;
using System.Windows.Threading;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(CalculationModel model)
    {
        InitializeComponent();
        _viewModel = new MainViewModel(model);
        _viewModel.AcidRatioDialogRequested += OnAcidRatioDialogRequested;
        DataContext = _viewModel;
    }

    private void OnAcidRatioDialogRequested(object? sender, bool offerManualShare) =>
        // Posted, so the dialog opens after the edit that asked for it has finished.
        Dispatcher.BeginInvoke(DispatcherPriority.Background, () => ShowAcidRatioDialog(offerManualShare));

    private void ShowAcidRatioDialog(bool offerManualShare)
    {
        var dialog = new AcidRatioDialog(_viewModel.AcidRatioInputText, offerManualShare, _viewModel.SetAcidRatio)
        {
            Owner = this,
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        if (dialog.ManualShareChosen)
        {
            _viewModel.SetAcidShareManually();
        }
    }
}
