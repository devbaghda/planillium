using System.Runtime.InteropServices;

namespace Planillium.App.Services;

/// <summary>
/// Mac version of the Windows NativeInput: which window is in front, and seconds since the last
/// keyboard/mouse input, and whether the screen is locked. Window titles need the macOS
/// "Accessibility" permission; without it nothing is recorded (never a crash).
/// The raw title is shaped like a Windows one by <see cref="MacWindowTitle"/>.
/// </summary>
internal static partial class NativeInput
{
    private const string AppServices = "/System/Library/Frameworks/ApplicationServices.framework/ApplicationServices";
    private const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";

    [DllImport(AppServices)] private static extern bool AXIsProcessTrusted();
    [DllImport(AppServices)] private static extern IntPtr AXUIElementCreateSystemWide();
    [DllImport("/usr/lib/libobjc.dylib")] private static extern IntPtr objc_getClass(string name);
    [DllImport("/usr/lib/libobjc.dylib")] private static extern IntPtr sel_registerName(string name);
    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")] private static extern IntPtr MsgSend(IntPtr target, IntPtr sel);
    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")] private static extern int MsgSendInt(IntPtr target, IntPtr sel);
    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")] private static extern void MsgSendBool(IntPtr target, IntPtr sel, bool arg);
    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")] private static extern bool MsgSendBool2(IntPtr target, IntPtr sel, IntPtr arg);
    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")] private static extern bool MsgSendSetLong(IntPtr target, IntPtr sel, long arg);

    /// <summary>Menu-bar-only app: no Dock icon. Info.plist LSUIElement is not enough, because Avalonia
    /// switches the process to a regular app at start-up; this sets it back (NSApplicationActivationPolicyAccessory = 1).</summary>
    /// <summary>A menu-bar-only app is not frontmost by itself: without this, Show()/Activate() leave the window behind other apps.</summary>
    internal static void BringToFront()
    {
        try
        {
            var app = MsgSend(objc_getClass("NSApplication"), sel_registerName("sharedApplication"));
            MsgSendBool(app, sel_registerName("activateIgnoringOtherApps:"), true);   // before macOS 14
            if (MsgSendBool2(app, sel_registerName("respondsToSelector:"), sel_registerName("activate")))
                MsgSend(app, sel_registerName("activate"));                           // macOS 14 and later
        }
        catch (Exception ex) { Log.Error("NativeInput.BringToFront", ex); }
    }

    internal static void HideDockIcon()
    {
        try { MsgSendSetLong(MsgSend(objc_getClass("NSApplication"), sel_registerName("sharedApplication")), sel_registerName("setActivationPolicy:"), 1); }
        catch (Exception ex) { Log.Error("NativeInput.HideDockIcon", ex); }
    }

    private readonly record struct FrontApp(int Pid, string? Name, string? BundleId);

    private static string? NsString(IntPtr ns) =>
        ns == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(MsgSend(ns, sel_registerName("UTF8String")));

    /// <summary>Frontmost app via NSWorkspace (never asks our own process through Accessibility,
    /// which crashes inside Avalonia's native window).</summary>
    private static FrontApp Frontmost()
    {
        var pool = IntPtr.Zero;
        try
        {
            pool = objc_autoreleasePoolPush();
            var ws = MsgSend(objc_getClass("NSWorkspace"), sel_registerName("sharedWorkspace"));
            var app = MsgSend(ws, sel_registerName("frontmostApplication"));
            if (app == IntPtr.Zero) return default;
            return new FrontApp(MsgSendInt(app, sel_registerName("processIdentifier")),
                NsString(MsgSend(app, sel_registerName("localizedName"))),
                NsString(MsgSend(app, sel_registerName("bundleIdentifier"))));
        }
        catch { return default; }
        finally { if (pool != IntPtr.Zero) objc_autoreleasePoolPop(pool); }
    }

    /// <summary>True while the screen is locked or another user's session is on the screen.</summary>
    internal static bool ScreenLocked()
    {
        var dict = IntPtr.Zero;
        try
        {
            dict = CGSessionCopyCurrentDictionary();
            if (dict == IntPtr.Zero) return false;
            return Flag(dict, "CGSSessionScreenIsLocked") == true || Flag(dict, "kCGSSessionOnConsoleKey") == false;
        }
        catch { return false; }
        finally { if (dict != IntPtr.Zero) CFRelease(dict); }
    }

    /// <summary>A yes/no entry of a CoreFoundation dictionary; null when absent.</summary>
    private static bool? Flag(IntPtr dict, string name)
    {
        var key = CFStringCreateWithCString(IntPtr.Zero, name, Utf8);
        try
        {
            var v = CFDictionaryGetValue(dict, key);   // borrowed reference: not released
            if (v == IntPtr.Zero) return null;
            if (CFGetTypeID(v) == CFBooleanGetTypeID()) return CFBooleanGetValue(v);
            const long CFNumberInt32 = 3;
            return CFNumberGetValue(v, CFNumberInt32, out var n) ? n != 0 : null;
        }
        finally { CFRelease(key); }
    }
    [DllImport(AppServices)] private static extern IntPtr AXUIElementCreateApplication(int pid);
    [DllImport(AppServices)] private static extern int AXUIElementCopyAttributeValue(IntPtr el, IntPtr attr, out IntPtr value);
    [DllImport(AppServices)] private static extern int AXUIElementGetPid(IntPtr el, out int pid);
    [DllImport(AppServices)] private static extern double CGEventSourceSecondsSinceLastEventType(int state, uint eventType);
    [DllImport(CoreFoundation)] private static extern IntPtr CFStringCreateWithCString(IntPtr alloc, string s, uint enc);
    [DllImport(CoreFoundation)] private static extern long CFStringGetLength(IntPtr s);
    [DllImport(CoreFoundation)] private static extern bool CFStringGetCString(IntPtr s, byte[] buf, long size, uint enc);
    [DllImport(CoreFoundation)] private static extern long CFGetTypeID(IntPtr o);
    [DllImport(CoreFoundation)] private static extern long CFStringGetTypeID();
    [DllImport(CoreFoundation)] private static extern void CFRelease(IntPtr o);
    [DllImport(CoreFoundation)] private static extern IntPtr CFRetain(IntPtr o);

    [DllImport(AppServices)] private static extern IntPtr CGSessionCopyCurrentDictionary();
    [DllImport(CoreFoundation)] private static extern IntPtr CFDictionaryGetValue(IntPtr dict, IntPtr key);
    [DllImport(CoreFoundation)] private static extern long CFBooleanGetTypeID();
    [DllImport(CoreFoundation)] [return: MarshalAs(UnmanagedType.I1)] private static extern bool CFBooleanGetValue(IntPtr b);
    [DllImport(CoreFoundation)] [return: MarshalAs(UnmanagedType.I1)] private static extern bool CFNumberGetValue(IntPtr n, long type, out int value);
    [DllImport("/usr/lib/libobjc.dylib")] private static extern IntPtr objc_autoreleasePoolPush();
    [DllImport("/usr/lib/libobjc.dylib")] private static extern void objc_autoreleasePoolPop(IntPtr pool);

    /// <summary>What the diary records while the screen is locked.</summary>
    internal const string LockedTitle = "Screen locked";

    private const uint Utf8 = 0x08000100;
    private static bool _warned;

    internal readonly record struct ForegroundWindowInfo(string RawTitle, uint ProcessId);

    /// <summary>True when macOS has granted this app the Accessibility permission.</summary>
    internal static bool HasPermission()
    {
        try { return AXIsProcessTrusted(); } catch { return false; }
    }

    private static string? Str(IntPtr cf)
    {
        if (cf == IntPtr.Zero || CFGetTypeID(cf) != CFStringGetTypeID()) return null;
        var n = CFStringGetLength(cf) * 4 + 1;
        var buf = new byte[n];
        return CFStringGetCString(cf, buf, n, Utf8)
            ? System.Text.Encoding.UTF8.GetString(buf, 0, Array.IndexOf(buf, (byte)0)) : null;
    }

    private static IntPtr Attr(IntPtr el, string name)
    {
        var key = CFStringCreateWithCString(IntPtr.Zero, name, Utf8);
        try { return AXUIElementCopyAttributeValue(el, key, out var v) == 0 ? v : IntPtr.Zero; }
        finally { CFRelease(key); }
    }

    /// <summary>The app's focused window, else its main window, else its first window; caller releases.</summary>
    private static IntPtr AnyWindow(IntPtr app)
    {
        var w = Attr(app, "AXFocusedWindow");
        if (w == IntPtr.Zero) w = Attr(app, "AXMainWindow");
        if (w != IntPtr.Zero) return w;
        var list = Attr(app, "AXWindows");
        if (list == IntPtr.Zero) return IntPtr.Zero;
        try
        {
            if (CFArrayGetCount(list) == 0) return IntPtr.Zero;
            var first = CFArrayGetValueAtIndex(list, 0);   // borrowed: keep it alive past the array
            return first == IntPtr.Zero ? IntPtr.Zero : CFRetain(first);
        }
        finally { CFRelease(list); }
    }

    internal static ForegroundWindowInfo Foreground()
    {
        if (ScreenLocked()) return new ForegroundWindowInfo(LockedTitle, (uint)Environment.ProcessId);
        if (!HasPermission())
        {
            if (!_warned) { _warned = true; Log.Warn("NativeInput.Foreground", "Accessibility permission missing - window titles are not recorded"); }
            return new ForegroundWindowInfo("", 0);
        }
        IntPtr sys = IntPtr.Zero, app = IntPtr.Zero, win = IntPtr.Zero;
        try
        {
            var front = Frontmost();
            var pid = front.Pid;
            if (pid <= 0) return new ForegroundWindowInfo("", 0);
            if (pid == Environment.ProcessId) return new ForegroundWindowInfo(AppInfo.DisplayName, (uint)pid);
            var processName = "";
            try { using var p = System.Diagnostics.Process.GetProcessById(pid); processName = p.ProcessName; } catch { }
            app = AXUIElementCreateApplication(pid);
            win = AnyWindow(app);
            if (win == IntPtr.Zero)
            {
                // Right after an app switch the window is not ready yet: one short retry, not a loop.
                System.Threading.Thread.Sleep(300);
                win = AnyWindow(app);
            }
            string? title = null;
            if (win != IntPtr.Zero)
            {
                var t = Attr(win, "AXTitle");
                title = Str(t);
                if (t != IntPtr.Zero) CFRelease(t);
            }
            if (front.BundleId == TelegramBundle && win != IntPtr.Zero)
                title = TelegramChatName(win) ?? title;
            if (front.BundleId == AnyDeskNames.Bundle && title != null)
                title = AnyDeskNames.Resolve(title, () => ReadAnyDeskBook(app));
            var raw = MacWindowTitle.Compose(title, front.Name, front.BundleId, processName);
            return new ForegroundWindowInfo(raw, (uint)pid);
        }
        catch (Exception ex)
        {
            Log.Error("NativeInput.Foreground", ex);
            return new ForegroundWindowInfo("", 0);
        }
        finally
        {
            foreach (var p in new[] { win, app, sys }) if (p != IntPtr.Zero) CFRelease(p);
        }
    }

    /// <summary>Seconds since the last keyboard/mouse input, system-wide (no permission needed).</summary>
    internal static double IdleSeconds()
    {
        try { return CGEventSourceSecondsSinceLastEventType(0, uint.MaxValue); }
        catch { return 0; }
    }
}
