using Avalonia.Controls;
using Planillium.App.Services;

namespace Planillium.App;

// Menu-bar icon (macOS status item). Closing the window hides it; Quit really quits.
public sealed partial class MainWindow
{
    private TrayIcon? _tray;
    private bool _trackingPaused;

    private void InitTray()
    {
        try
        {
            // Avalonia's macOS tray icon never raises Clicked (its status item only knows menus). An empty
            // menu opens nothing visible, but menuWillOpen still fires: that is the one-click event.
            var menu = new NativeMenu();
            menu.Opening += (_, _) => ShowFromTray();
            _tray = new TrayIcon { ToolTipText = AppInfo.DisplayName, Menu = menu, Icon = LoadTrayIcon(NotificationCenter.HasUnread), IsVisible = true };
            _tray.Clicked += (_, _) => ShowFromTray();
            NotificationCenter.UnreadChanged += OnUnreadChanged;
        }
        catch (Exception ex)
        {
            Log.Error("InitTray (window close will quit instead)", ex);
            _tray = null; _reallyClose = true;
        }
    }

    private static WindowIcon? LoadTrayIcon(bool badged)
    {
        try
        {
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://Planillium.Mac/Assets/icon.png"));
            var bmp = new Avalonia.Media.Imaging.Bitmap(stream);
            var rtb = new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize(44, 44), new Vector(96, 96));
            using (var ctx = rtb.CreateDrawingContext())
            {
                ctx.DrawImage(bmp, new Rect(0, 0, bmp.Size.Width, bmp.Size.Height), new Rect(0, 0, 44, 44));
                if (badged)
                {
                    ctx.DrawEllipse(Avalonia.Media.Brushes.White, null, new Point(35, 35), 9, 9);
                    ctx.DrawEllipse(new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromRgb(224, 43, 43)), null, new Point(35, 35), 7.5, 7.5);
                }
            }
            return new WindowIcon(rtb);
        }
        catch (Exception ex) { Log.Error("LoadTrayIcon", ex); return null; }
    }

    private void OnUnreadChanged()
    {
        if (_tray is null) return;
        _dq.TryEnqueue(() => { try { _tray.Icon = LoadTrayIcon(NotificationCenter.HasUnread); } catch (Exception ex) { Log.Error("OnUnreadChanged", ex); } });
    }

    private void DisposeTray()
    {
        NotificationCenter.UnreadChanged -= OnUnreadChanged;
        _tray?.Dispose();
    }

    /// <summary>Called by a click on the status pill in the sidebar (the tray icon has no menu: one click opens the window).</summary>
    private void TogglePauseTracking()
    {
        if (Tracker is { Running: true })
        {
            Tracker.Stop();
            _trackingPaused = true;
            ActivityText.Text = "Paused";
            ActivityDot.Fill = Ui.Brush(CategoryStyle.BrushKey(DiaryCategory.Neutral));
            ActivityWindow.Text = "";
        }
        else
        {
            _trackingPaused = false;
            StartTracker();
        }
        RaiseTrackingStateChanged();
    }

    public void HideToTray() => Hide();

    /// <summary>Activates the open pop-up if there is one. Activating this window instead would raise it
    /// over its own pop-up, which then looks closed until the window is clicked.</summary>
    internal void ActivateFront()
    {
        Window front = this;
        while (front.OwnedWindows.LastOrDefault(w => w.IsVisible) is { } child) front = child;
        front.Activate();
    }

    // The tray click arrives while the menu is still tracking; activation then is ignored. Repeat once it closes.
    private void DelayedFront()
    {
        var t = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        t.Tick += (_, _) => { t.Stop(); ActivateFront(); NativeInput.BringToFront(); };
        t.Start();
    }

    private void ShowFromTray()
    {
        _dq.TryEnqueue(() =>
        {
            try { Log.Info("ShowFromTray"); Show(); if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal; ActivateFront(); NativeInput.BringToFront(); DelayedFront(); }
            catch (Exception ex) { Log.Error("MainWindow.ShowFromTray", ex); }
        });
    }
}
