using System.Runtime.InteropServices;

namespace Planillium.App.Services;

// Telegram for Mac puts the account in its window title ("Telegram @ David"), never the chat.
// The chat name is only in the chat header: a button whose description is the chat name and whose
// value is the status ("last seen recently", "online", "12 members"). Found 9 Dec 2026.
internal static partial class NativeInput
{
    internal const string TelegramBundle = "ru.keepcoder.Telegram";

    [DllImport(CoreFoundation)] private static extern long CFArrayGetCount(IntPtr a);
    [DllImport(CoreFoundation)] private static extern IntPtr CFArrayGetValueAtIndex(IntPtr a, long i);

    private const int MaxNodes = 600;   // the header sits early; stops a long message list costing time

    /// <summary>Chat name from Telegram's chat header, or null when no chat is open or the layout differs.</summary>
    private static string? TelegramChatName(IntPtr window)
    {
        string? candidate = null;
        var seen = 0;
        string? Walk(IntPtr el)
        {
            if (++seen > MaxNodes) return null;
            var role = Attr(el, "AXRole");
            var roleName = Str(role);
            if (role != IntPtr.Zero) CFRelease(role);
            if (roleName == "AXButton")
            {
                var d = Attr(el, "AXDescription"); var desc = Str(d); if (d != IntPtr.Zero) CFRelease(d);
                var v = Attr(el, "AXValue"); var val = Str(v); if (v != IntPtr.Zero) CFRelease(v);
                // The chat-level Call / Search buttons follow the header button directly.
                if (desc is "Call" or "Search") return candidate;
                if (!string.IsNullOrWhiteSpace(desc) && !string.IsNullOrWhiteSpace(val)) candidate = desc;
            }
            var kids = Attr(el, "AXChildren");
            if (kids == IntPtr.Zero) return null;
            try
            {
                var n = CFArrayGetCount(kids);
                for (long i = 0; i < n; i++)
                {
                    var found = Walk(CFArrayGetValueAtIndex(kids, i));
                    if (found != null || seen > MaxNodes) return found;
                }
            }
            finally { CFRelease(kids); }
            return null;
        }
        return Walk(window);
    }
}
