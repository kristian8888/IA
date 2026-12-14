using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Kyndryl.M365.ProactiveAdmin360;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        base.OnStartup(e);
    }

    private static string DiagnosticPath()
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kyndryl", "M365ProactiveAdmin360", "Logs");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "startup-diagnostic.log");
    }

    private static void WriteDiagnostic(string source, object? error)
    {
        try { File.AppendAllText(DiagnosticPath(), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " [" + source + "] " + error + Environment.NewLine + Environment.NewLine); }
        catch { }
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        WriteDiagnostic("WPF Dispatcher", e.Exception);
        MessageBox.Show("Se ha producido un error en la interfaz. La aplicación intentará permanecer abierta.\n\n" + e.Exception.Message +
            "\n\nRegistro: " + DiagnosticPath(), "Kyndryl M365 Proactive Admin 360", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        => WriteDiagnostic("AppDomain fatal=" + e.IsTerminating, e.ExceptionObject);

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        WriteDiagnostic("Unobserved Task", e.Exception);
        e.SetObserved();
    }
}