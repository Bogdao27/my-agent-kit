using System.Windows;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Ticket 02 replaces the in-memory store with the catalog.json store.
        var model = new CalculationModel(
            new InMemoryCatalogStore(InitialCatalog.Components),
            DateOnly.FromDateTime(DateTime.Today));
        DataContext = new MainViewModel(model);
    }
}
