using System.Text.RegularExpressions;

namespace Planillium.App.Services;

/// <summary>
/// Turns a Mac window title plus the app's identity into the shape Windows titles have,
/// "&lt;title&gt; - &lt;app&gt;", which the shared rules (AppNames, learned rules) read the app from.
/// </summary>
internal static class MacWindowTitle
{
    // Capturing group: the separators stay in the split result.
    private static readonly Regex Separator = new("( [-—–] )");
    private static readonly Regex BrowserState = new(
        @"^(Audio playing|Audio muted|Camera recording|Microphone recording|Camera and microphone recording|(High )?memory usage\b.*)$",
        RegexOptions.IgnoreCase);
    private static readonly Regex AdobeYear = new(@" 20\d\d$");

    // Only where the Mac name differs from the Windows one.
    private static readonly Dictionary<string, string> ByBundle = new(StringComparer.OrdinalIgnoreCase)
    {
        ["com.microsoft.VSCode"] = "Visual Studio Code",
        ["com.microsoft.teams2"] = "Microsoft Teams",
        ["com.microsoft.teams"] = "Microsoft Teams",
        ["org.mozilla.firefox"] = "Mozilla Firefox",
    };

    private static string Clean(string? s) =>
        (s ?? "").Replace("​", "").Replace("‎", "").Replace("‏", "").Trim();

    /// <param name="processName">.NET process name — the same value the shared WindowTitleResolver
    /// looks up. When it recognises a messenger it appends the app name itself, so we must not.</param>
    internal static string Compose(string? windowTitle, string? localizedName, string? bundleId, string processName)
    {
        var local = Clean(localizedName);
        if (local.Length == 0) local = processName;
        var app = bundleId != null && ByBundle.TryGetValue(bundleId, out var known) ? known : local;
        if (app.StartsWith("Adobe ", StringComparison.Ordinal)) app = AdobeYear.Replace(app, "");

        var title = Clean(windowTitle);
        var isBrowser = AppNames.Browsers.Contains(app);
        title = StripOwnName(title, new[] { app, local }, isBrowser);
        // VS Code separates "file — project" with a long dash on Mac, a hyphen on Windows.
        if (app == "Visual Studio Code") title = title.Replace(" — ", " - ");

        if (MessengerApps.ByExeName.ContainsKey((processName + ".exe").ToLowerInvariant())) return title;
        return title.Length == 0 || title.Equals(app, StringComparison.OrdinalIgnoreCase) ? app : $"{title} - {app}";
    }

    /// <summary>Removes the app name some Mac apps already put at the end of the title (browsers may add
    /// a profile name after it, and a status such as "Audio playing" before it).</summary>
    private static string StripOwnName(string title, string[] names, bool isBrowser)
    {
        var parts = Separator.Split(title).ToList();   // segment, separator, segment, ...
        bool IsName(string s) => names.Any(n => s.Equals(n, StringComparison.OrdinalIgnoreCase));
        var last = parts.Count - 1;
        var cut = IsName(parts[last]) ? last
                : isBrowser && last >= 4 && IsName(parts[last - 2]) ? last - 2
                : -1;
        if (cut >= 0) parts.RemoveRange(Math.Max(0, cut - 1), parts.Count - Math.Max(0, cut - 1));
        if (isBrowser)
            while (parts.Count >= 3 && BrowserState.IsMatch(parts[^1])) parts.RemoveRange(parts.Count - 2, 2);
        return string.Concat(parts);
    }
}
