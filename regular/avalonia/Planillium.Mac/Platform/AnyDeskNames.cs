using System.Text.Json;
using System.Text.RegularExpressions;

namespace Planillium.App.Services;

/// <summary>
/// AnyDesk titles its session window with the remote's ID ("1 234 567 890"); the PC's name is only in
/// the Address Book window. This remembers ID -> name (read from that window) so the diary can show the name.
/// </summary>
internal static class AnyDeskNames
{
    internal const string Bundle = "com.philandro.anydesk";

    private static readonly Regex IdShape = new(@"^\d(?: ?\d){8,}$");
    private static readonly TimeSpan Normal = TimeSpan.FromMinutes(5), WhenUnknown = TimeSpan.FromMinutes(1);
    private static readonly object Gate = new();
    private static Dictionary<string, string>? _names;
    private static DateTime _lastRead = DateTime.MinValue;

    /// <summary>Digits of an AnyDesk ID, or null when the text is not shaped like one.</summary>
    internal static string? IdOf(string? text)
    {
        var t = (text ?? "").Trim();
        return IdShape.IsMatch(t) ? t.Replace(" ", "") : null;
    }

    /// <summary>The title to record: the remembered name, else the title unchanged. <paramref name="readBook"/>
    /// returns (ID text, name) pairs from the Address Book window, or null when that window is not there.</summary>
    internal static string Resolve(string title, Func<IReadOnlyList<(string Id, string Name)>?> readBook, DateTime? now = null)
    {
        var id = IdOf(title);
        if (id == null) return title;
        var t = now ?? DateTime.UtcNow;
        lock (Gate)
        {
            var names = Load();
            var due = t - _lastRead >= (names.ContainsKey(id) ? Normal : WhenUnknown);
            if (due)
            {
                _lastRead = t;
                if (readBook() is { } rows && Learn(names, rows)) Save(names);
            }
            return names.TryGetValue(id, out var name) ? name : title;
        }
    }

    /// <summary>Adds or updates names; true when something changed.</summary>
    internal static bool Learn(Dictionary<string, string> names, IEnumerable<(string Id, string Name)> rows)
    {
        var changed = false;
        foreach (var (idText, name) in rows)
        {
            var id = IdOf(idText);
            var n = name.Trim();
            if (id == null || n.Length == 0 || names.TryGetValue(id, out var old) && old == n) continue;
            names[id] = n;
            changed = true;
        }
        return changed;
    }

    private static string FilePath => Path.Combine(AppPaths.Root, "anydesk-names.json");

    private static Dictionary<string, string> Load()
    {
        if (_names != null) return _names;
        try { _names = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(FilePath)); }
        catch { /* missing or corrupt: start empty */ }
        return _names ??= new();
    }

    private static void Save(Dictionary<string, string> names)
    {
        try { File.WriteAllText(FilePath, JsonSerializer.Serialize(names)); }
        catch (Exception ex) { Log.Error("AnyDeskNames.Save", ex); }
    }
}
