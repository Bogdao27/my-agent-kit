using System.IO;
using System.Windows;
using System.Windows.Threading;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

public partial class App : Application
{
    public const string Title = "Калькулятор навесок";

    /// <summary>The catalog lives next to the program (the build output, or the deploy folder).</summary>
    private static string CatalogPath => Path.Combine(AppContext.BaseDirectory, "catalog.json");

    private SingleInstance? _singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // A second launch wakes the open calculator and exits before it reads the catalog or opens a window.
        _singleInstance = SingleInstance.TryStart();
        if (_singleInstance is null)
        {
            Shutdown();
            return;
        }

        _singleInstance.ActivateOnSignal(this);
        DispatcherUnhandledException += OnCatalogSaveFailed;

        CalculationModel model;
        try
        {
            model = new CalculationModel(new JsonFileCatalogStore(CatalogPath), DateOnly.FromDateTime(DateTime.Today));
        }
        catch (CatalogFileException error)
        {
            // Never touch an unreadable catalog: the user fixes it in Notepad and starts again.
            MessageBox.Show(
                error.Message + "\n\nФайл не изменён. Исправьте его в Блокноте и запустите программу снова.",
                Title, MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        new MainWindow(model).Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _singleInstance?.Dispose();
        base.OnExit(e);
    }

    /// <summary>A new Component or Acid ratio could not be saved; the model changed nothing, so the work goes on.</summary>
    private static void OnCatalogSaveFailed(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        if (e.Exception is not CatalogFileException error)
        {
            return;
        }

        MessageBox.Show(error.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }
}
