using System.Runtime.InteropServices;

namespace Planillium.App;

/// <summary>See-through window, as on Windows. Avalonia's Window.Opacity only fades the drawn content over a
/// solid window (the colours wash out), so the macOS window's own alpha is set instead (2026-11-29).</summary>
internal static class WindowOpacity
{
    [DllImport("/usr/lib/libobjc.A.dylib")] private static extern IntPtr sel_registerName(string name);
    [DllImport("/usr/lib/libobjc.A.dylib")] private static extern void objc_msgSend(IntPtr receiver, IntPtr selector, double value);

    public static void Set(Window window, double alpha)
    {
        if (window.TryGetPlatformHandle() is { HandleDescriptor: "NSWindow" } h && h.Handle != IntPtr.Zero)
            objc_msgSend(h.Handle, sel_registerName("setAlphaValue:"), alpha);
    }
}
