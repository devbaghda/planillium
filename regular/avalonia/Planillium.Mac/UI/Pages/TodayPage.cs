using Planillium.App.Dialogs;
using Planillium.App.Models;
using Planillium.App.Services;

namespace Planillium.App.Pages;

public sealed partial class TodayPage : Page
{
    private const double MaxContentWidth = 880;
    private const string TickTickBand = "ticktick";

    // Folded bands, by Plan.Id (and TickTickBand, folded at start). Render() rebuilds the bands on every
    // action, so the fold state and each box's scroll position live on the page instance.
    private readonly HashSet<string> _closed = new() { TickTickBand };
    private readonly Dictionary<string, ScrollBox> _boxes = new();
    private readonly Dictionary<string, double> _offsets = new();
    private int _fixedTop;   // rows above the plan bands: title, overdue banner, save error
    private int _inserted;   // rows the last Render() added between those and TickTick

    public TodayPage()
    {
        InitializeComponent();
    }

    private void AddSection(Control c) => ContentColumn.Children.Insert(_fixedTop + _inserted++, c);

    private void ClearSections()
    {
        // A folded box reports no scroll position, so its saved one is kept.
        foreach (var (id, box) in _boxes)
            if (box.IsVisible) _offsets[id] = box.Scroller.Offset.Y;
        _boxes.Clear();
        while (_inserted > 0) { ContentColumn.Children.RemoveAt(_fixedTop); _inserted--; }
    }

    // See PageLayout's own doc comment — every page but Settings (which uses a different,
    // already-fixed layout) shares this one implementation now instead of its own copy.
    private void RootScroller_SizeChanged(object sender, SizeChangedEventArgs e) =>
        PageLayout.CenterContent(RootScroller, ContentColumn, MaxContentWidth, e.NewSize);

    // NavigationCacheMode="Enabled" (see XAML) keeps this instance alive
    // across menu switches instead of reconstructing the whole page — and
    // its C#-built UI tree plus a DB open — every single time. OnNavigatedTo
    // (not Loaded) fires on every navigation TO this page, cached or not,
    // so the content still refreshes each visit.
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        Render();
        _ = Views.TickTickSection.LoadAsync(TickTickHost, state => TickTickMeta.Text = state);
        if (MainWindow.Instance is MainWindow win)
        {
            // Render() already succeeded (or was caught) above — a failure
            // in either of these await calls must not look identical to
            // "the prompt just isn't due today," so it gets its own log
            // context instead of only reaching the app-wide handler.
            try
            {
                await NameSetupDialog.EnsureShownAsync(win);
                await KickoffDialog.Trigger(win);
            }
            catch (Exception ex)
            {
                Log.Error("TodayPage.OnNavigatedTo (first-run/kickoff prompts)", ex);
            }
        }
    }

    private async void Review_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (MainWindow.Instance is MainWindow win)
        {
            await ReviewDialog.ShowAsync(win);
            Render();
        }
    }

    private async void Replan_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var plans = PlanStore.LoadActivePlans();
        List<(Plan Plan, AssignedTask Task, int DaysOverdue)> overdue;
        using (var db = new Database())
        using (var score = new ScoreService(plans, db))
            overdue = score.OverdueAsOf(DateOnly.FromDateTime(DateTime.Today));
        if (overdue.Count == 0) return;

        var ok = await ReplanOverdueDialog.ShowAsync(XamlRoot, plans, overdue);
        if (ok == true)
        {
            MainWindow.Instance?.RefreshScore();
            Render();
        }
        else if (ok == false)
        {
            Render();
            SaveErrorBar.IsOpen = true;
        }
    }

    // TickTick section lives in Views/TickTickSection (network I/O out of
    // this page's rendering code).

    /// <summary>Internal (not private) so MainWindow's day-change watcher can force a
    /// refresh when the calendar date rolls over while this cached page instance stays on
    /// screen — previously the only way to see a new day's tasks/date was to switch away to
    /// another page and back, since NavigationCacheMode="Enabled" means OnNavigatedTo (the
    /// only place this was called from) doesn't fire again on its own overnight (2026-07-24
    /// user report).</summary>
    internal void Render()
    {
        // See TaskNoteView.ResetActiveEdits' doc comment — every note widget below is about
        // to be rebuilt from scratch regardless of why this Render() was called.
        Views.TaskNoteView.ResetActiveEdits();
        ClearSections();
        // Every render clears any stale error from a previous failed save —
        // otherwise the banner outlives the failure it reported, even once
        // later actions succeed fine (round-5 audit finding #7).
        SaveErrorBar.IsOpen = false;
        // App language is English — don't let the OS locale mix in Cyrillic
        // day names (audit finding #16).
        Subtitle.Text = DateTime.Today.ToDisplayDateWithYear();

        List<Plan> plans;
        Dictionary<(string, int, string), bool> completions;
        try
        {
            plans = PlanStore.LoadActivePlans();
            using var db = new Database();
            completions = db.LoadCompletions();

            var totalOverdue = 0;

            if (plans.Count == 0)
            {
                MainWindow.Instance?.SetTodayDot(false);
                OverdueBar.IsOpen = false;
                AddSection(Views.EmptyPlansState.Build(this,
                    "Generate one with Claude, paste your own, or load a plan file.", Render));
                return;
            }

            foreach (var plan in plans)
            {
                var tasks = PlanStore.TasksFor(plan, db, completions);
                var notes = db.LoadTaskNotes(plan.Id);
                var planDay = plan.PlanDay;
                // Every branching decision (not started yet? day off? what's overdue/due
                // today? eligible for "get a head start"?) lives in this one pure call —
                // the loop below just plays the result back as UI, so a purely visual
                // change here can no longer accidentally shift any of those decisions
                // (audit finding #5, same reasoning GetAheadEligibility was already
                // extracted for).
                var view = BuildPlanView(plan, tasks, planDay);
                var list = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
                totalOverdue += view.Overdue.Count;
                var done = view.Today.Count(t => t.Completed);

                void AddOverdue()
                {
                    if (view.Overdue.Count == 0) return;
                    list.Children.Add(GroupLabel($"OVERDUE · {view.Overdue.Count}", danger: true));
                    AddRows(list, view.Overdue, t => TaskRow(t, plan, notes.GetValueOrDefault(t.Task.Text)));
                }

                if (view.NotStartedMessage is { } notStarted)
                {
                    list.Children.Add(Muted(notStarted));
                }
                // Day off shows its message first, then any overdue section below it —
                // a normal day shows overdue first with no day-off message at all, so
                // this stays two branches (matching the original order exactly) rather
                // than one shared block reordering either case.
                else if (view.DayOff)
                {
                    list.Children.Add(Muted("🌴 Day off — no tasks scheduled today."));
                    AddOverdue();
                }
                else
                {
                    AddOverdue();
                    if (view.Today.Count > 0)
                    {
                        list.Children.Add(GroupLabel($"TODAY · {done} OF {view.Today.Count} DONE"));
                        AddRows(list, view.Today, t => TaskRow(t, plan, notes.GetValueOrDefault(t.Task.Text)));
                    }
                    else if (view.NoTasksMessage is { } noTasks)
                    {
                        list.Children.Add(Muted(noTasks));
                    }

                    if (view.Eligible is { } eligible)
                    {
                        list.Children.Add(GroupLabel(eligible.TodayClear
                            ? "GET A HEAD START ON TOMORROW?"
                            : "ALSO ON DECK FOR TOMORROW"));
                        AddRows(list, eligible.TomorrowTasks, t => GetAheadRow(t, plan));
                    }
                }

                var box = new ScrollBox(list);
                _boxes[plan.Id] = box;
                var header = Band.Header(view.Header, BandMeta(view, done), box, plan.Name, plan.Id, _closed);
                AddSection(header);
                AddSection(box);
                if (_offsets.TryGetValue(plan.Id, out var y) && y > 0)
                    box.WhenLaidOut(() => box.Scroller.Offset = new Vector(0, y));
            }

            if (totalOverdue > 0)
            {
                OverdueBar.Message =
                    $"{totalOverdue} overdue task{(totalOverdue == 1 ? " is" : "s are")} costing you points daily.";
                OverdueBar.IsOpen = true;
            }
            else
            {
                OverdueBar.IsOpen = false;
            }
            // Sidebar dot follows the banner decision above, nothing else (G6).
            MainWindow.Instance?.SetTodayDot(totalOverdue > 0);
        }
        catch (Exception ex)
        {
            // The MENTOR_ROOT hint used to be stacked onto the on-screen message too,
            // reading as two different pieces of advice glued together (2026-07-18 audit
            // finding R10-10) — it's genuinely useful, just belongs in the log next to the
            // exception it explains, not as a second sentence in the user-facing text.
            Log.Error("TodayPage.Render (if the app isn't next to the data folder, set MENTOR_ROOT)", ex);
            AddSection(Muted(Log.Friendly("Couldn't load your plan data", ex)));
        }
    }

    /// <summary>Total overdue tasks across active plans, counted with the same BuildPlanView
    /// call Render() uses for its banner, so the sidebar Today dot (G6) cannot disagree with
    /// the banner. Used when the Today page is not the one rendering (other pages' actions,
    /// startup).</summary>
    internal static int CountOverdue(List<Plan> plans, Database db,
        Dictionary<(string, int, string), bool> completions)
    {
        var total = 0;
        foreach (var plan in plans)
        {
            var tasks = PlanStore.TasksFor(plan, db, completions);
            total += BuildPlanView(plan, tasks, plan.PlanDay).Overdue.Count;
        }
        return total;
    }

    /// <summary>Everything Render()'s per-plan loop needs to know, decided once, up
    /// front, as plain data — see the call site's comment (audit finding #5).</summary>
    private sealed record PlanTodayView(
        string Header, string? NotStartedMessage, bool DayOff,
        List<AssignedTask> Overdue, List<AssignedTask> Today, string? NoTasksMessage,
        (List<AssignedTask> TomorrowTasks, bool TodayClear)? Eligible);

    private static PlanTodayView BuildPlanView(Plan plan, List<AssignedTask> tasks, int planDay)
    {
        // ProgressDay, not planDay: the header states how far through the plan the user
        // actually is, which stalls on an unfinished day instead of advancing with the
        // calendar (2026-08-04 request — see Plan.ProgressDay). Everything below still keys
        // off planDay, since what's due/overdue today is a calendar question, not a
        // progress one.
        var header = $"{plan.Name}  ·  Day {plan.ProgressDay(tasks, plan.TotalDaysComputed)} " +
                     $"of {plan.TotalDaysComputed}";
        if (planDay <= 0)
            return new PlanTodayView(header,
                $"Starts {plan.StartDateParsed.ToDisplayDateNumeric()} — {1 - planDay} day(s) to go.",
                false, new List<AssignedTask>(), new List<AssignedTask>(), null, null);

        var overdue = tasks.Where(t => t.Overdue).OrderBy(t => t.AssignedDay).ToList();

        // Today itself is an excluded weekday — nothing is due, and the day counter
        // hasn't advanced, so without this check "today's tasks" would just re-show
        // yesterday's (already completed) ones instead of a clean day-off state.
        if (plan.IsExcluded(DateOnly.FromDateTime(DateTime.Today)))
            return new PlanTodayView(header, null, true, overdue, new List<AssignedTask>(), null, null);

        var today = tasks.Where(t => t.AssignedDay == planDay).ToList();
        var done = today.Count(t => t.Completed);
        // today.Count == 0 here means no task was ever scheduled for this plan day (a
        // gap day, not a completed one) — "great work!" would be congratulating for
        // nothing, so this message only applies when there's also no overdue work.
        var noTasksMessage = today.Count == 0 && overdue.Count == 0
            ? "No tasks scheduled for today." : null;
        var eligible = GetAheadEligibility(plan, tasks, overdue.Count, today.Count, done);

        return new PlanTodayView(header, null, false, overdue, today, noTasksMessage, eligible);
    }

    /// <summary>The "offer tomorrow's tasks early" business rule, pulled out of Render()
    /// so a purely visual change to that method can no longer accidentally shift when
    /// this fires (round-5 audit finding #18) — this rule alone has already been tuned
    /// more than once (2026-07-09 audit finding #13). Returns null when not eligible.</summary>
    private static (List<AssignedTask> TomorrowTasks, bool TodayClear)? GetAheadEligibility(
        Plan plan, List<AssignedTask> tasks, int overdueCount, int todayCount, int done)
    {
        // No overdue work, and at least one task today is already done (or there was
        // never anything scheduled) — offer to pull tomorrow's tasks forward instead of
        // making the user dig for "Move to today" on the Schedule page. Used to require
        // *every* task today to be done first; now any amount of progress is enough to ask.
        if (overdueCount != 0 || (todayCount != 0 && done == 0)) return null;

        var tomorrowDay = plan.PlanDay + 1;
        if (plan.IsExcluded(plan.DateForPlanDay(tomorrowDay))) return null;

        var tomorrowTasks = tasks.Where(t => t.AssignedDay == tomorrowDay && !t.Completed).ToList();
        if (tomorrowTasks.Count == 0) return null;

        // today.Count == 0 or done == today.Count means today is genuinely clear —
        // confident copy. Otherwise this is firing on partial progress (as little as
        // one task done), so the header shouldn't read as if today were finished
        // (2026-07-09 audit finding #13).
        var todayClear = todayCount == 0 || done == todayCount;
        return (tomorrowTasks, todayClear);
    }

    // ── section building blocks ──────────────────────────────────────────

    /// <summary>The right-hand side of a plan's band header: what is late and how far today is.</summary>
    private static TextBlock BandMeta(PlanTodayView view, int done)
    {
        var meta = new TextBlock();
        var parts = new List<(string Text, string? BrushKey)>();
        if (view.Overdue.Count > 0) parts.Add(($"{view.Overdue.Count} overdue", "SystemFillColorCriticalBrush"));
        var state = view.NotStartedMessage != null ? "not started"
            : view.DayOff ? "day off"
            : view.Today.Count > 0 ? $"{done} of {view.Today.Count} done today"
            : "no tasks today";
        parts.Add(((parts.Count > 0 ? " · " : "") + state, null));
        Ui.StatusRuns(meta, "TextFillColorTertiaryBrush", parts.ToArray());
        return meta;
    }

    private static TextBlock GroupLabel(string text, bool danger = false) => new()
    {
        Text = text,
        FontSize = 11,
        FontWeight = FontWeights.SemiBold,
        CharacterSpacing = 60,
        Foreground = Ui.Brush(
            danger ? "SystemFillColorCriticalBrush" : "TextFillColorTertiaryBrush"),
        Margin = new Thickness(14, 8, 14, 2),
    };

    private static TextBlock Muted(string text) => new()
    {
        Text = text,
        TextWrapping = TextWrapping.Wrap,
        Foreground = Ui.Brush("TextFillColorTertiaryBrush"),
        Margin = new Thickness(14, 8, 14, 4),
    };

    /// <summary>Task rows of one group, with a line between neighbours.</summary>
    private static void AddRows<T>(StackPanel list, List<T> items, Func<T, UIElement> rowBuilder)
    {
        for (var i = 0; i < items.Count; i++)
        {
            if (i > 0) list.Children.Add(Band.Divider());
            list.Children.Add(rowBuilder(items[i]));
        }
    }

    /// <summary>Shared by GetAheadRow and TaskRow — both used to build this
    /// identical block by hand (2026-07-14 round-6 audit finding #10), and
    /// had already drifted (GetAheadRow always showed it, TaskRow only for
    /// an incomplete task) by the time that was caught.</summary>
    private static TextBlock? DurationLabel(int? mins) =>
        mins is int m ? new TextBlock
        {
            Text = $"{m}m",
            FontSize = 12,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = Ui.Brush("TextFillColorTertiaryBrush"),
        } : null;

    /// <summary>The right-edge column of a row: duration and links, in the order given.</summary>
    private static StackPanel Actions(params Control?[] items)
    {
        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Top,
        };
        foreach (var c in items)
        {
            if (c == null) continue;
            c.VerticalAlignment = VerticalAlignment.Center;
            actions.Children.Add(c);
        }
        return actions;
    }

    private HyperlinkButton? DetailsLink(AssignedTask item) =>
        item.Task.Detail is { Length: > 0 }
            ? TaskDetailsLink.Build(XamlRoot, item.Task, new Thickness(0), VerticalAlignment.Center)
            : null;

    private Grid GetAheadRow(AssignedTask item, Plan plan)
    {
        var grid = new Grid { Margin = new Thickness(14, 6, 14, 6), ColumnSpacing = 12 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var textCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        textCol.Children.Add(new TextBlock { Text = item.Task.Text, TextWrapping = TextWrapping.Wrap });
        if (item.Task.MentorNote is { Length: > 0 } mentor)
            textCol.Children.Add(new TextBlock
            {
                Text = "💡 " + mentor, TextWrapping = TextWrapping.Wrap, FontSize = 12,
                Foreground = Ui.Brush("TextFillColorTertiaryBrush"),
            });
        grid.Children.Add(textCol);

        var start = new Button { Content = "Start now", FontSize = 12, Padding = new Thickness(10, 3) };
        Ui.Name(start, $"Start now: {item.Task.Text}");
        start.Click += (_, _) => PlanScoreAction.Run(plan,
            (score, p) => score.MoveTaskToToday(p, item.Task.Text), "TodayPage.GetAhead",
            ok => { Render(); MainWindow.Instance?.RefreshScore(); if (!ok) SaveErrorBar.IsOpen = true; });

        var actions = Actions(DurationLabel(item.Task.DurationMin), start, DetailsLink(item));
        Grid.SetColumn(actions, 1);
        grid.Children.Add(actions);
        return grid;
    }

    private Grid TaskRow(AssignedTask item, Plan plan, string? note)
    {
        var grid = new Grid { Margin = new Thickness(14, 6, 14, 6), ColumnSpacing = 10 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var check = new CheckBox
        {
            IsChecked = item.Completed,
            MinWidth = 0, MinHeight = 0,
            Padding = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Top,
        };
        // Without a name a screen reader announces 75 bare "checkbox"es.
        Ui.Name(check, item.Task.Text);
        check.Checked += (_, _) => Toggle(item, plan, true);
        check.Unchecked += (_, _) => Toggle(item, plan, false);
        grid.Children.Add(check);

        var textCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        textCol.Children.Add(new TextBlock
        {
            Text = item.Task.Text,
            TextWrapping = TextWrapping.Wrap,
            FontWeight = item.Completed ? FontWeights.Normal : FontWeights.SemiBold,
            Foreground = Views.TaskRowStyle.TitleForeground(item),
        });

        // Overdue status and the mentor note are independent facts — an overdue task still deserves
        // its "why this matters" line. They share one caption so a row stays two lines.
        var caption = new List<(string Text, string? BrushKey)>();
        if (item.Overdue)
        {
            // "N day(s) late" carries the status colour; "— from day N" stays regular.
            var late = Math.Max(0, plan.PlanDay - item.AssignedDay);
            caption.Add(($"{late} day{(late == 1 ? "" : "s")} late", "SystemFillColorCriticalBrush"));
            caption.Add(($" — from day {item.AssignedDay}", null));
        }
        if (item.Task.MentorNote is { Length: > 0 } mentor)
            caption.Add(((caption.Count > 0 ? " · " : "") + "💡 " + mentor, null));
        if (caption.Count > 0)
        {
            var line = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12 };
            Ui.StatusRuns(line, "TextFillColorTertiaryBrush", caption.ToArray());
            textCol.Children.Add(line);
        }

        var noteParts = Views.TaskNoteView.Build(note, plan.Id, item.Task.Text, "TodayPage.SetTaskNote",
            onError: () => SaveErrorBar.IsOpen = true);
        textCol.Children.Add(noteParts.Body);
        Grid.SetColumn(textCol, 1);
        grid.Children.Add(textCol);

        // The "explanation of tasks" — detail is the concrete how-to, which
        // (unlike the mentor note) never had anywhere to display at all.
        var actions = Actions(item.Completed ? null : DurationLabel(item.Task.DurationMin),
            noteParts.Link, DetailsLink(item));
        Grid.SetColumn(actions, 2);
        grid.Children.Add(actions);
        return grid;
    }

    private void Toggle(AssignedTask item, Plan plan, bool done)
    {
        try
        {
            using var db = new Database();
            db.SaveCompletion(plan.Id, item.AssignedDay, item.Task.Text, done);
            item.Completed = done;
            Render();
            MainWindow.Instance?.RefreshScore();
        }
        catch (Exception ex)
        {
            // Likely: the poll thread's own connection briefly held the
            // write lock. Logged either way, but a failed completion write
            // must not vanish silently — the checkbox would otherwise just
            // stay showing the new, unsaved state forever, since without
            // this Render() call nothing here ever refreshes it back to
            // what's actually in the database (round-5 audit finding #4).
            // Plan ID + day, not the task text — the log file has no
            // retention/redaction of its own, unlike the diary it sits
            // alongside (privacy audit).
            Log.Error($"Toggle completion '{plan.Id}' day {item.AssignedDay}", ex);
            Render();
            SaveErrorBar.IsOpen = true;
        }
    }
}