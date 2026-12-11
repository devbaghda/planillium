namespace Planillium.App.Services;

// AnyDesk's Address Book window lists each saved PC as a table row: an image cell, a name cell, an ID cell.
// Found 11 Dec 2026 with a live session. Rows are read through their static texts, so a layout change
// gives no pairs (the diary then keeps the ID), never a crash.
internal static partial class NativeInput
{
    private const int MaxBookNodes = 1500;

    /// <summary>(ID text, name) pairs from AnyDesk's Address Book window, or null when that window is not open.</summary>
    private static IReadOnlyList<(string Id, string Name)>? ReadAnyDeskBook(IntPtr app)
    {
        var list = Attr(app, "AXWindows");
        if (list == IntPtr.Zero) return null;
        try
        {
            for (long i = 0, n = CFArrayGetCount(list); i < n; i++)
            {
                var win = CFArrayGetValueAtIndex(list, i);   // borrowed
                var t = Attr(win, "AXTitle");
                var title = Str(t);
                if (t != IntPtr.Zero) CFRelease(t);
                if (title != "Address Book") continue;
                var rows = new List<(string, string)>();
                var seen = 0;
                var done = false;
                CollectRows(win, false, rows, ref seen, ref done);
                return rows;
            }
            return null;
        }
        finally { CFRelease(list); }
    }

    // Only the first table counts: the side panel holds more tables ("Address", "AnyDesk ID" labels).
    // A row's name cell holds the name and an ID-shaped number; the next cell holds the ID as the session
    // window shows it. Every ID-shaped text of the row maps to the name.
    private static void CollectRows(IntPtr el, bool inTable, List<(string, string)> rows, ref int seen, ref bool done)
    {
        if (done || ++seen > MaxBookNodes) return;
        var role = Attr(el, "AXRole");
        var roleName = Str(role);
        if (role != IntPtr.Zero) CFRelease(role);
        if (roleName == "AXTable") inTable = true;
        if (roleName == "AXRow" && inTable)
        {
            var texts = new List<string>();
            RowTexts(el, texts, ref seen);
            var name = texts.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s) && AnyDeskNames.IdOf(s) == null);
            if (name != null) foreach (var id in texts.Where(s => AnyDeskNames.IdOf(s) != null)) rows.Add((id, name));
            return;
        }
        var kids = Attr(el, "AXChildren");
        if (kids == IntPtr.Zero) return;
        try
        {
            for (long i = 0, n = CFArrayGetCount(kids); i < n && seen <= MaxBookNodes; i++)
                CollectRows(CFArrayGetValueAtIndex(kids, i), inTable, rows, ref seen, ref done);
        }
        finally { CFRelease(kids); }
        if (roleName == "AXTable") done = true;
    }

    private static void RowTexts(IntPtr el, List<string> texts, ref int seen)
    {
        if (++seen > MaxBookNodes) return;
        var role = Attr(el, "AXRole");
        var isText = Str(role) == "AXStaticText";   // an image cell's value is a string describing the image
        if (role != IntPtr.Zero) CFRelease(role);
        if (isText)
        {
            var v = Attr(el, "AXValue");
            var s = Str(v);
            if (v != IntPtr.Zero) CFRelease(v);
            if (s != null) texts.Add(s);
        }
        var kids = Attr(el, "AXChildren");
        if (kids == IntPtr.Zero) return;
        try
        {
            for (long i = 0, n = CFArrayGetCount(kids); i < n && seen <= MaxBookNodes; i++)
                RowTexts(CFArrayGetValueAtIndex(kids, i), texts, ref seen);
        }
        finally { CFRelease(kids); }
    }
}
