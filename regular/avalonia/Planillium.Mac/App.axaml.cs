using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Planillium.App.Services;

namespace Planillium.Mac;

public partial class App : Application
{
    public static Window? MainWindow => (Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

    public override void Initialize()
    {
        CalendarSizing.Register();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (AppPaths.MissingScratchFolder is { } missing)
            {
                Console.Error.WriteLine($"Planillium can't start: the data folder MENTOR_ROOT points at does not exist: {missing}");
                Environment.Exit(1);
            }
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            try
            {
                _ = AppPaths.Root;
                Log.Info($"{AppInfo.DisplayName} (Mac) starting");
                var win = new Planillium.App.MainWindow();
                NativeInput.HideDockIcon();
                win.Opened += (_, _) => NativeInput.HideDockIcon();
                // The lifetime shows whatever is set as MainWindow, so hiding it here would not hold. A first
                // run still opens the window: the name and tracking notice must be seen.
                if (Environment.GetCommandLineArgs().Contains("--minimized") && !Planillium.App.Dialogs.NameSetupDialog.ShouldShow())
                    win.StartTrackingOnce();
                else
                    desktop.MainWindow = win;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Planillium can't start: {ex.Message}");
                Log.Error("Startup failed", ex);
                Environment.Exit(1);
            }
        }
        base.OnFrameworkInitializationCompleted();
    }
}
