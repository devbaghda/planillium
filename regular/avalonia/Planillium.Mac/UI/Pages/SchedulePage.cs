using Planillium.App.Models;
using Planillium.App.Services;
using Planillium.App.Views;

namespace Planillium.App.Pages;

/// <summary>
/// Day-by-day plan timeline — the WinUI counterpart of the Python app's
/// schedule dialog. Same operations, same DB semantics: "Move to today"
/// (swap + shift the days between), "Day off" (shift everything from that
/// day forward), both via ScoreService so the shared contract stays in one place.
/// </summary>
public sealed partial class SchedulePage : Page
{
    private const double MaxContentWidth = 860;

    // Plan.Id of every plan the user has folded. Render() rebuilds every plan's UI from scratch on every
    // save/toggle/day rollover, so the fold state and each box's scroll position live on the page instance.
    private readonly HashSet<string> _collapsedPlans = new();
    private readonly Dictionary<string, ScrollBox> _boxes = new();
    private readonly Dictionary<string, double> _offsets = new();
    // The height each day card really had, so a rebuilt box keeps its length and its scroll position.
    private readonly Dictionary<(string PlanId, int Day), double> _dayHeights = new();

    private void AddSection(Control c) => ContentColumn.Children.Add(c);

    private void ClearSections()
    {
        // A folded box reports no scroll position, so its saved one is kept.
        foreach (var (id, box) in _boxes)
            if (box.IsVisible && box.Scroller.Offset.Y > 0) _offsets[id] = box.Scroller.Offset.Y;
        _boxes.Clear();
        while (ContentColumn.Children.Count > _fixedTop) ContentColumn.Children.RemoveAt(_fixedTop);
    }

    public SchedulePage()
    {
        InitializeComponent();
    }

    // See PageLayout's own doc comment.
    private void Scroller_SizeChanged(object sender, SizeChangedEventArgs e) =>
        PageLayout.CenterContent(Scroller, ContentColumn, MaxContentWidth, e.NewSize);

    // NavigationCacheMode="Enabled" (see XAML) reuses this instance across
    // menu switches instead of reconstructing the page + reopening the DB
    // every time; OnNavigatedTo fires every visit (cached or not), unlike
    // Loaded which would only fire once for a reused instance.
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        Render(scrollToToday: true);
    }

    private static Brush Res(string key) => Ui.Brush(key);

    /// <summary>Internal (not private) so MainWindow's day-change watcher can force a
    /// refresh when the calendar date rolls over while this cached page stays on screen —
    /// see TodayPage.Render's matching doc comment for the full reasoning (2026-07-24 user
    /// report).</summary>
    /// <param name="scrollToToday">Whether each plan's box should open with today at its top. True only
    /// when the page is opened; after a user action or MainWindow's midnight refresh the boxes stay where
    /// they are (2026-07-24 audit finding #3; 2026-11-30 one-page layout).</param>
    internal void Render(bool scrollToToday = false)
    {
        // See TaskNoteView.ResetActiveEdits' doc comment — every note widget below is about
        // to be rebuilt from scratch regardless of why this Render() was called.
        TaskNoteView.ResetActiveEdits();
        ClearSections();
        // Every render clears any stale error from a previous failed save —
        // otherwise the banner outlives the failure it reported, even once
        // later actions succeed fine (round-5 audit finding #7).
        SaveErrorBar.IsOpen = false;

        List<Plan> plans;
        try
        {
            plans = PlanStore.LoadActivePlans();
        }
        catch (Exception ex)
        {
            Log.Error("SchedulePage.Render (plans)", ex);
            AddSection(new TextBlock { Text = Log.Friendly("Couldn't load your plans", ex) });
            return;
        }

        if (plans.Count == 0)
        {
            // Shares Today's exact empty-state panel now, rather than a hand-built
            // near-copy that had already drifted in wording (round-5 audit finding #19;
            // originally added to match Today per 2026-07-09 audit finding #33).
            Subtitle.Text = "No active plans.";
            AddSection(Views.EmptyPlansState.Build(this,
                "Add a plan on the Plans page, or right here, to see it on your schedule.", () => Render(scrollToToday: true)));
            return;
        }
        Subtitle.Text = "Move tasks, take days off — the plan flexes, the goal doesn't.";

        try
        {
            using var db = new Database();
            using var score = new ScoreService(plans, db);
            var completions = db.LoadCompletions();

            foreach (var plan in plans)
                RenderPlan(plan, db, score, completions, scrollToToday);
        }
        catch (Exception ex)
        {
            Log.Error("SchedulePage.Render", ex);
            AddSection(new TextBlock { Text = Log.Friendly("Couldn't load your schedule", ex) });
        }
    }

    private void RenderPlan(Plan plan, Database db, ScoreService score,
        Dictionary<(string, int, string), bool> completions, bool scrollToToday)
    {
        var planDay = plan.PlanDay;
        var tasks = PlanStore.TasksFor(plan, db, completions);
        var notes = db.LoadTaskNotes(plan.Id);
        var daysOff = score.DaysOff(plan.Id);
        var byDay = tasks.GroupBy(t => t.AssignedDay)
                         .ToDictionary(g => g.Key, g => g.ToList());
        var lastDay = Math.Max(plan.TotalDaysComputed,
                               tasks.Count > 0 ? tasks.Max(t => t.AssignedDay) : 1);

        // Each plan gets its own scroll box. Cards are built only near the visible part (LazyItem); a
        // virtualizing ItemsRepeater here drew days out of order and left the end of the box blank
        // (2026-11-30, 0q).
        var days = new StackPanel { Spacing = 8, Margin = new Thickness(8) };
        var todayIndex = -1;

        // Cap the empty-future window to 3 weeks out; anything with real
        // content (tasks, or marked off) still always renders regardless
        // of distance, so nothing actually useful is hidden.
        var lookahead = planDay + 21;
        for (var day = 1; day <= lastDay; day++)
        {
            var isToday = day == planDay;
            var isOff = daysOff.Contains(day);
            var dayTasks = byDay.TryGetValue(day, out var list) ? list : new List<AssignedTask>();
            // The past is history: skip empty days that are already gone.
            if (day < planDay && dayTasks.Count == 0 && !isOff) continue;
            if (day > lookahead && dayTasks.Count == 0 && !isOff) continue;

            var d = day;
            // Expected height: the heading line plus about one two-line row per task.
            var expected = _dayHeights.TryGetValue((plan.Id, d), out var known)
                ? known : 36 + Math.Max(20, 45 * dayTasks.Count);
            var item = new LazyItem(() => DayCard(plan, d, isToday, isOff, dayTasks, notes), expected);
            item.SizeChanged += (_, e) => { if (item.Child != null) _dayHeights[(plan.Id, d)] = e.NewSize.Height; };
            if (isToday) todayIndex = days.Children.Count;
            days.Children.Add(item);
        }

        var box = new ScrollBox(days);
        _boxes[plan.Id] = box;
        // Progress day, matching Today/Plans — planDay (the calendar day) still drives
        // everything inside: which card is highlighted as today, what counts as
        // overdue, where the box opens (2026-08-04, Plan.ProgressDay).
        AddSection(Band.Header($"{plan.Name} — day {plan.ProgressDay(tasks, lastDay)} of {lastDay}", null,
            box, plan.Name, plan.Id, _collapsedPlans));
        AddSection(box);

        // Position this plan's own box: on today when the page is opened (or never positioned),
        // otherwise where it was before the rebuild. A folded box does this when first unfolded.
        if (scrollToToday) _offsets.Remove(plan.Id);
        if (_offsets.TryGetValue(plan.Id, out var y))
            box.WhenLaidOut(() => box.Scroller.Offset = new Vector(0, y));
        else if (todayIndex >= 0)
        {
            var idx = todayIndex;
            box.WhenLaidOut(() => ShowAtTop(box.Scroller, days, idx));
        }
    }

    /// <summary>Scrolls a plan's box so day <paramref name="index"/> is at its top, moving that box only
    /// (BringIntoView would also scroll the page).</summary>
    private static void ShowAtTop(ScrollViewer scroller, Panel days, int index)
    {
        // Build the days around the target first, so their real heights are in place before measuring.
        for (var i = Math.Max(0, index - 6); i < Math.Min(days.Children.Count, index + 8); i++)
            (days.Children[i] as LazyItem)?.Build();
        scroller.UpdateLayout();
        if (days.Children[index].TranslatePoint(new Point(0, 0), days) is not { } at) return;
        scroller.Offset = new Vector(0, Math.Max(0, at.Y + days.Margin.Top - 6));
    }

    private FrameworkElement DayCard(Plan plan, int day, bool isToday, bool isOff,
        List<AssignedTask> dayTasks, Dictionary<string, string> notes)
    {
        var planDay = plan.PlanDay;
        var date = plan.DateForPlanDay(day);
        var overdueCount = dayTasks.Count(t => t.Overdue);

        var body = new StackPanel();
        var heading = new Grid
        {
            Margin = new Thickness(14, 8, 14, 4), MinHeight = 20,
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
        };
        var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        header.Children.Add(new TextBlock
        {
            Text = $"Day {day}",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
        });
        header.Children.Add(new TextBlock
        {
            // English day names regardless of OS locale — same rule as everywhere.
            Text = date.ToDisplayDate(),
            FontSize = 12,
            Foreground = Res("TextFillColorTertiaryBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        });
        if (isToday) header.Children.Add(Chip("Today", "AccentFillColorDefaultBrush", onAccent: true));
        if (isOff) header.Children.Add(Chip("Day off", "SubtleFillColorSecondaryBrush"));
        if (overdueCount > 0)
            header.Children.Add(Chip($"{overdueCount} overdue", "SystemFillColorCriticalBackgroundBrush"));
        heading.Children.Add(header);
        body.Children.Add(heading);

        // Day-off toggle: only meaningful from today onward.
        if (day >= planDay)
        {
            var toggle = new HyperlinkButton
            {
                Content = isOff ? "Undo day off" : "Day off",
                FontSize = 12,
                Padding = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
            };
            Ui.Name(toggle,
                $"{(isOff ? "Undo day off" : "Day off")}: {date.ToDisplayDateFull()}");
            var d = day;
            toggle.Click += (_, _) => PlanScoreAction.Run(plan,
                (score, p) => { if (isOff) score.UnmarkDayOff(p, d); else score.MarkDayOff(p, d); },
                "SchedulePage.DayOff",
                ok => { Render(); MainWindow.Instance?.RefreshScore(); if (!ok) SaveErrorBar.IsOpen = true; });
            Grid.SetColumn(toggle, 1);
            heading.Children.Add(toggle);
        }

        if (dayTasks.Count == 0 && !isOff)
            body.Children.Add(new TextBlock
            {
                Text = "No tasks",
                FontSize = 12,
                Foreground = Res("TextFillColorTertiaryBrush"),
                Margin = new Thickness(14, 0, 14, 8),
            });

        var first = true;
        foreach (var t in dayTasks.OrderBy(t => t.Completed))
        {
            if (!first) body.Children.Add(Band.Divider());
            first = false;
            body.Children.Add(TaskRow(plan, t, planDay, notes.GetValueOrDefault(t.Task.Text)));
        }

        return new Border
        {
            Background = Res("CardBackgroundFillColorDefaultBrush"),
            BorderBrush = isToday ? Res("AccentFillColorDefaultBrush")
                                  : Res("CardStrokeColorDefaultBrush"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Child = body,
        };
    }

    private FrameworkElement TaskRow(Plan plan, AssignedTask t, int planDay, string? note)
    {
        var row = new Grid { Margin = new Thickness(14, 6, 14, 6), ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        // A real checkbox, not a status glyph \u2014 marking done by mistake must
        // be reversible right here, not only on the Today page.
        var check = new CheckBox
        {
            IsChecked = t.Completed,
            MinWidth = 0, MinHeight = 0,
            Padding = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Top,
        };
        Ui.Name(check, t.Task.Text);
        check.Checked += (_, _) => ToggleDone(plan, t, true);
        check.Unchecked += (_, _) => ToggleDone(plan, t, false);
        Grid.SetColumn(check, 0);
        row.Children.Add(check);

        var textPanel = new StackPanel();
        var title = new TextBlock
        {
            Text = t.Task.Text,
            TextWrapping = TextWrapping.Wrap,
            Foreground = TaskRowStyle.TitleForeground(t),
        };
        textPanel.Children.Add(title);
        var meta = new List<string>();
        if (t.Task.DurationMin is int dur) meta.Add($"{dur} min");
        if (t.AssignedDay != t.OriginalDay) meta.Add($"moved from day {t.OriginalDay}");
        // Same "N day(s) late" caption Today shows — overdue used to be
        // color-only here, which loses the signal for anyone who can't
        // rely on color (2026-07-09 audit finding #17). Now the identical
        // shared method, not a second hand-typed copy (round-5 audit
        // finding #31).
        if (meta.Count > 0 || t.Overdue)
        {
            var caption = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };
            var plain = string.Join(" · ", meta);
            if (t.Overdue)
            {
                // The shared caption is "<N day(s) late> — from day <D>"; only the first part is coloured.
                var late = t.OverdueCaption(planDay).Split(" — ", 2);
                Ui.StatusRuns(caption, "TextFillColorTertiaryBrush",
                    (plain.Length > 0 ? plain + " · " : "", null),
                    (late[0], "SystemFillColorCriticalBrush"),
                    (" — " + late[1], null));
            }
            else Ui.StatusRuns(caption, "TextFillColorTertiaryBrush", (plain, null));
            textPanel.Children.Add(caption);
        }
        var noteParts = TaskNoteView.Build(note, plan.Id, t.Task.Text, "SchedulePage.SetTaskNote",
            onError: () => SaveErrorBar.IsOpen = true);
        textPanel.Children.Add(noteParts.Body);
        Grid.SetColumn(textPanel, 1);
        row.Children.Add(textPanel);

        // Move/Reschedule and Details are independent — a task can be both
        // overdue and have a detail worth reading — so they share one
        // action column instead of competing for it.
        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Top,
        };

        if (!t.Completed)
        {
            if (t.AssignedDay > planDay)
            {
                var move = new HyperlinkButton
                {
                    Content = "Move to today",
                    FontSize = 12,
                    Padding = new Thickness(0),
                    VerticalAlignment = VerticalAlignment.Top,
                };
                Ui.Name(move, $"Move to today: {t.Task.Text}");
                move.Click += (_, _) => PlanScoreAction.Run(plan,
                    (score, p) => score.MoveTaskToToday(p, t.Task.Text), "SchedulePage.MoveToToday",
                    ok => { Render(); MainWindow.Instance?.RefreshScore(); if (!ok) SaveErrorBar.IsOpen = true; });
                actions.Children.Add(move);
            }

            // Reschedule to a specific day is available for every open task,
            // not just overdue ones — a future task's own day can turn out
            // to be inconvenient too, and this is the only action that lets
            // you pick exactly which day, whereas "Move to today" only ever
            // targets today. The accrued penalty for any already-late days
            // stands; this only stops it from accruing further.
            var reschedule = new HyperlinkButton
            {
                Content = "Reschedule…",
                FontSize = 12,
                Padding = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Top,
            };
            Ui.Name(reschedule, $"Reschedule: {t.Task.Text}");
            reschedule.Click += async (_, _) =>
            {
                var ok = await Dialogs.RescheduleTaskDialog.ShowAsync(XamlRoot, plan, t);
                if (ok == true)
                {
                    Render();
                    MainWindow.Instance?.RefreshScore();
                }
                else if (ok == false)
                {
                    // Render() resets SaveErrorBar — set it after, not before, or the reset wipes it.
                    Render();
                    SaveErrorBar.IsOpen = true;
                }
            };
            actions.Children.Add(reschedule);
        }

        noteParts.Link.VerticalAlignment = VerticalAlignment.Top;
        actions.Children.Add(noteParts.Link);

        if (t.Task.Detail is { Length: > 0 })
        {
            var details = TaskDetailsLink.Build(XamlRoot, t.Task,
                new Thickness(0), VerticalAlignment.Top);
            actions.Children.Add(details);
        }

        Grid.SetColumn(actions, 2);
        row.Children.Add(actions);

        return row;
    }

    private void ToggleDone(Plan plan, AssignedTask t, bool done)
    {
        var ok = true;
        try
        {
            using var db = new Database();
            db.SaveCompletion(plan.Id, t.AssignedDay, t.Task.Text, done);
            t.Completed = done;
            MainWindow.Instance?.RefreshScore();
        }
        catch (Exception ex)
        {
            // Plan ID + day, not the task text — the log file has no
            // retention/redaction of its own, unlike the diary it sits
            // alongside (privacy audit finding).
            Log.Error($"SchedulePage.ToggleDone '{plan.Id}' day {t.AssignedDay}", ex);
            ok = false;
        }
        // Render() resets SaveErrorBar — set it after, not before, or the reset wipes it.
        Render();
        if (!ok) SaveErrorBar.IsOpen = true;
    }

    private static Border Chip(string text, string brushKey, bool onAccent = false) => new()
    {
        Background = Ui.Brush(brushKey),
        CornerRadius = new CornerRadius(6),
        Padding = new Thickness(8, 1, 8, 2),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock
        {
            Text = text,
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = Ui.Brush(
                onAccent ? "TextOnAccentFillColorPrimaryBrush" : "TextFillColorSecondaryBrush"),
        },
    };
}