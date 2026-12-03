using Avalonia;

namespace Planillium.Mac;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Mac browsers the shared (Windows) list does not know: without them the page is not split out
        // and page rules never match (DuckDuckGo game session, 2 Dec 2026).
        foreach (var b in new[] { "duckduckgo", "arc", "vivaldi", "orion", "zen", "zen browser", "firefox developer edition" })
            Planillium.App.Services.AppNames.Browsers.Add(b);
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
