using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using CititorRSS.Jaws.Services;
using CititorRSS.Jaws.Services.Statistics;
using CititorRSS.Jaws.Localization;

namespace CititorRSS.Jaws;

public partial class App : Application
{
    private SingleInstanceGuard? _singleInstanceGuard;

    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        // Erorile din afara firului interfeței nu au dialog; lasă măcar raportul tehnic în folderul de diagnostic.
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception) TryWriteErrorReport(exception);
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            TryWriteErrorReport(args.Exception);
            args.SetObserved();
        };
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnWindowLoaded), true);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        _singleInstanceGuard = SingleInstanceGuard.TryAcquire(@"Local\OrizontRSS.SingleInstance");
        if (_singleInstanceGuard is null)
        {
            UiCulture.Apply(UiCulture.Automatic);
            MessageBox.Show(
                UiText.Translate("Orizont RSS este deja deschis. Este permisă o singură instanță. Folosește combinația Alt+Tab pentru a reveni la fereastra deja deschisă."),
                "Orizont RSS",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown(1);
            return;
        }

        RuntimeLog.Start(DiagnosticFolder);
        RuntimeLog.Write($"Pornire Orizont RSS {typeof(App).Assembly.GetName().Version}; {Environment.OSVersion}.");
        UiCulture.Apply(FeedStore.LoadUiLanguageForStartup());
        ColorThemeManager.Apply(ColorThemeManager.Windows);
        base.OnStartup(e);
        PontesStatistics.Enable();
        var window = new MainWindow();
        MainWindow = window;
        // Prima pornire se numără după încărcarea ferestrei principale, o singură dată pe profil.
        window.Loaded += (_, _) => PontesStatistics.RecordOnce(PontesAction.FirstRun);
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        RuntimeLog.Write($"Oprire, cod {e.ApplicationExitCode}.");
        _singleInstanceGuard?.Dispose();
        _singleInstanceGuard = null;
        base.OnExit(e);
    }


    private static void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is Window window && ReferenceEquals(e.OriginalSource, window))
        {
            UiLocalizer.Apply(window);
            ButtonIcons.ApplyTo(window);
        }
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var reportPath = TryWriteErrorReport(e.Exception);
        var location = string.IsNullOrWhiteSpace(reportPath)
            ? string.Empty
            : UiText.Format("\n\nUn raport tehnic a fost salvat în:\n{0}", reportPath);
        MessageBox.Show(
            UiText.Format("Orizont RSS a întâmpinat o eroare neașteptată și a oprit comanda curentă. Este posibil ca ultima modificare să nu fi fost salvată.\n\nÎnchide și redeschide aplicația înainte de a repeta operația.\n\nDetalii: {0}{1}", e.Exception.Message, location),
            UiText.Translate("Eroare neașteptată — Orizont RSS"),
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }

    private static string DiagnosticFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CititorRSS-JAWS", "diagnostic");

    private static string? TryWriteErrorReport(Exception exception)
    {
        try
        {
            var folder = DiagnosticFolder;
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, $"eroare-{DateTime.Now:yyyy-MM-dd-HHmmss}.txt");
            var report = new StringBuilder()
                .AppendLine(UiText.Translate("Orizont RSS — raport de eroare neașteptată"))
                .AppendLine(UiText.Format("Moment: {0}", DateTimeOffset.Now.ToString("O")))
                .AppendLine(UiText.Format("Sistem: {0}", Environment.OSVersion))
                .AppendLine(UiText.Format("Proces pe 64 de biți: {0}", Environment.Is64BitProcess))
                .AppendLine()
                // Textul excepției poate conține adrese cu chei sau antete; îl filtrăm înainte de scriere.
                .AppendLine(SensitiveText.Redact(exception.ToString()))
                .ToString();
            File.WriteAllText(path, report, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            RuntimeLog.Write($"Eroare neașteptată: {exception.GetType().Name}; raport: {Path.GetFileName(path)}.");
            return path;
        }
        catch
        {
            return null;
        }
    }
}
