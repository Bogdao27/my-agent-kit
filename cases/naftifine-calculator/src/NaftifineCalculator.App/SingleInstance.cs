using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;

namespace NaftifineCalculator.App;

/// <summary>
/// Keeps one calculator per Windows session. The first process owns a named mutex and waits on a named event;
/// a later process signals that event, so the first one brings its window to the front, and then exits.
/// </summary>
internal sealed class SingleInstance : IDisposable
{
    private const string MutexName = @"Local\NaftifineCalculator.SingleInstance";
    private const string ActivateEventName = @"Local\NaftifineCalculator.Activate";
    private const int AnyProcess = -1; // ASFW_ANY

    private readonly Mutex _mutex;
    private readonly EventWaitHandle _activateEvent;
    private RegisteredWaitHandle? _activateWait;

    private SingleInstance(Mutex mutex, EventWaitHandle activateEvent)
    {
        _mutex = mutex;
        _activateEvent = activateEvent;
    }

    /// <summary>
    /// Returns the instance guard for the first process. A later process wakes the first one and gets null:
    /// it must exit without opening a window.
    /// </summary>
    public static SingleInstance? TryStart()
    {
        var mutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
        var activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ActivateEventName);
        if (createdNew)
        {
            return new SingleInstance(mutex, activateEvent);
        }

        // This process was started by the user, so it may hand the right to take the foreground to the first one.
        AllowSetForegroundWindow(AnyProcess);
        activateEvent.Set();
        activateEvent.Dispose();
        mutex.Dispose();
        return null;
    }

    /// <summary>Brings the application's main window to the front each time a later launch signals.</summary>
    public void ActivateOnSignal(Application application)
    {
        _activateWait = ThreadPool.RegisterWaitForSingleObject(
            _activateEvent,
            (_, _) => application.Dispatcher.BeginInvoke(DispatcherPriority.Normal, () => BringToFront(application.MainWindow)),
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);
    }

    private static void BringToFront(Window? window)
    {
        if (window is null)
        {
            return;
        }

        if (window.WindowState == WindowState.Minimized)
        {
            window.WindowState = WindowState.Normal;
        }

        window.Show();
        if (!window.Activate())
        {
            // Activation refused (the window is not in the foreground session): lift it above the others at least.
            window.Topmost = true;
            window.Topmost = false;
        }
    }

    public void Dispose()
    {
        _activateWait?.Unregister(null);
        _activateEvent.Dispose();
        _mutex.ReleaseMutex();
        _mutex.Dispose();
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AllowSetForegroundWindow(int processId);
}
