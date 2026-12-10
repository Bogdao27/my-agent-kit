using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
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

    /// <summary>Opens the standard Windows print dialog and prints the Weighing sheet to the chosen printer or PDF.</summary>
    private void OnPrint(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.CanPrint)
        {
            return;
        }

        var sheet = _viewModel.PrintedSheet;
        var dialog = new PrintDialog();
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var document = WeighingSheetDocument.Build(sheet, dialog.PrintableAreaWidth, dialog.PrintableAreaHeight);
        dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, sheet.Title);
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
