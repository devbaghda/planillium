using Planillium.App.Dialogs;
using Planillium.App.Services;

namespace Planillium.App;

// ActivityTracker wiring and the sidebar status pill — see MainWindow.xaml.cs
// for the file split.
public sealed partial class MainWindow
{
    /// <summary>Fires whenever the tray's Pause/Resume tracking toggle changes state, so a
    /// page that's already open (Settings) can refresh its own tracker-status text without
    /// needing to be re-navigated to (2026-07-23 UX re-audit: toggling from the tray while
    /// Settings was already the open page left its status paragraph describing stale state).</summary>
    public event Action? TrackingStateChanged;

    internal void RaiseTrackingStateChanged() => TrackingStateChanged?.Invoke();

    /// <summary>Stop and re-create the tracker — Settings saves call this so
    /// new keywords/thresholds apply immediately. Respects a tray-initiated pause
    /// (2026-07-23 re-audit finding): an unrelated Settings edit or diary
    /// re-categorization used to silently un-pause tracking and leave the tray's
    /// "Resume tracking" label lying about what was actually running. While paused,
    /// this just stops and stays stopped — the new config takes effect whenever the
    /// user resumes from the tray themselves.</summary>
    /// <summary>G9b: re-reads the learned rules into the running tracker (no restart, no gap in tracking).</summary>
    public void ReloadTrackerRules() => Tracker?.ReloadRules();

    public void RestartTracker()
    {
        var resumeFrom = Tracker?.StopForRestart();
        Tracker = null;
        if (_trackingPaused) return;
        StartTracker(resumeFrom);
    }

    /// <summary>
    /// The first-run tracking disclosure must finish — be shown and
    /// dismissed by the user — before the tracker's poll timer can capture
    /// anything. Previously this only happened to hold true by incidental
    /// timing (TodayPage's OnNavigatedTo requested the dialog, but this
    /// constructor's call to StartTracker() didn't wait on it — an async
    /// void method returns control to its caller at the first await, so the
    /// constructor carried on and started tracking regardless). A slow
    /// first launch could start capturing/logging the foreground window
    /// before the user had seen or dismissed the notice (2026-07-09 privacy
    /// audit finding #2). This makes the ordering an actual code dependency
    /// instead of a coincidence.
    /// </summary>
    private async Task InitTrackingAsync()
    {
        // Both call sites (MainWindow.xaml.cs) fire this as a discarded
        // "_ = InitTrackingAsync()" — an unguarded fault here becomes an unobserved task
        // exception (invisible until GC finalization) and the practical effect is tracking
        // silently never starts, with nothing in the log to explain why. Every structurally
        // similar fire-and-forget call elsewhere in this file already catches for exactly
        // this reason; these two were the one sibling that didn't (2026-07-18 audit finding
        // R11-02).
        try
        {
            await NameSetupDialog.EnsureShownAsync(this);
            StartTracker();
        }
        catch (Exception ex)
        {
            Log.Error("InitTrackingAsync", ex);
        }
    }

    /// <param name="resumeFrom">Last poll time of the tracker being replaced, when this is an
    /// in-app restart — beats the last diary row's end as the "last seen" seed, which lags real
    /// time and made a Settings save look like an absence (2026-10-01).</param>
    private void StartTracker(DateTime? resumeFrom = null)
    {
        // Always start — the tracker itself pauses per-poll whenever the
        // Python app is running, whichever order the two were launched in.
        try
        {
            Tracker?.Stop();   // never two at once, whichever path got here
            Tracker = new ActivityTracker(ConfigService.Root);
            Tracker.OnStatus += (cls, window) => _dq.TryEnqueue(() => UpdatePill(cls, window));
            Tracker.OnAlert += (title, msg) => _dq.TryEnqueue(() => Notify(title, msg));
            // async lambda (not a discarded "_ = Trigger(...)") so a fault
            // inside PromptRouter/ShowAsync is actually caught and logged
            // instead of becoming an unobserved task exception — the exact
            // silent-failure shape already seen once from this same call
            // (2026-07-09 log: XamlRoot missing inside IdleReturnDialog,
            // never surfaced until finalization). A prompt that silently
            // never shows and never logs is indistinguishable from "the
            // gap was never detected at all," which made the 2026-07-15
            // missing-morning-prompt report hard to diagnose from the code
            // alone — this at least closes that blind spot going forward.
            Tracker.OnIdleReturn += (mins, start) => _dq.TryEnqueue(async () =>
            {
                try { await IdleReturnDialog.Trigger(this, mins, start); }
                catch (Exception ex) { Log.Error("IdleReturnDialog.Trigger", ex); }
            });
            DateTime? lastDiaryEnd = null;
            try
            {
                using var db = new Database();
                lastDiaryEnd = db.LastDiaryEnd();
            }
            catch (Exception ex) { Log.Error("StartTracker.LastDiaryEnd", ex); }
            Tracker.Start(resumeFrom ?? lastDiaryEnd);
            Log.Info("StartTracker: tracking started");
        }
        catch (Exception ex)
        {
            Log.Error("StartTracker", ex);
            ActivityText.Text = "Tracker unavailable";
        }
    }

    private void UpdatePill(string cls, string window)
    {
        // Color comes from the shared CategoryStyle.BrushKey table (Services/CategoryStyle.cs)
        // — this pill used to keep its own independent copy that had drifted from the Reports
        // page's colors for "paid" and the neutral default (round-7 audit finding #3).
        var label = cls switch
        {
            DiaryCategory.OnPlan => "On plan",
            DiaryCategory.OffPlan => "Off plan",
            DiaryCategory.Paid => "Paid time",
            DiaryCategory.DayOff => "Day off",
            _ => "Neutral",
        };
        ActivityText.Text = Tracker?.OffPlanMinutes is int m and > 0
            ? $"{label} · {m}m" : label;
        ActivityDot.Fill = Ui.Brush(CategoryStyle.BrushKey(cls));

        var app = window.Split('–', '—', '-')[0].Trim();
        ActivityWindow.Text = app.Length > 60 ? app[..60] + "…" : app;
    }

    private Avalonia.Threading.DispatcherTimer? _lockTimer;
    private bool _screenLocked;

    /// <summary>macOS counterpart of the Windows session-lock message: looks every few seconds and
    /// tells the tracker the moment the screen becomes locked.</summary>
    private void StartLockWatcher()
    {
        _lockTimer = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        _lockTimer.Tick += (_, _) =>
        {
            var locked = NativeInput.ScreenLocked();
            if (locked == _screenLocked) return;
            _screenLocked = locked;
            Log.Info(locked ? "Screen locked" : "Screen unlocked");
            if (locked) Tracker?.NotifySessionLocked();
        };
        _lockTimer.Start();
    }

    private static void Notify(string title, string message) => ToastNotifier.Show(title, message, tag: null);
}
