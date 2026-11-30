namespace Planillium.App.Pages;

// Code replacements for the WinUI .xaml files of the small pages: they create the elements the
// page code refers to by name and wire the same handlers. Layout values mirror the XAML.
internal static class Shell
{
    public static InfoBar SaveError(double bottom) => new()
    {
        Severity = InfoBarSeverity.Error, IsOpen = false, IsClosable = true,
        Title = "Couldn't save that change",
        Message = "The database was briefly busy — try again in a moment.",
        Margin = new Thickness(0, 0, 0, bottom),
    };

    public static TextBlock SectionLabel(string text) => new()
    {
        Text = text, FontSize = 11, FontWeight = FontWeight.SemiBold, CharacterSpacing = 60,
        Margin = new Thickness(2, 26, 0, 8), Foreground = Ui.Muted,
    };

    public static (ScrollViewer scroller, StackPanel column) Frame(Thickness padding, double spacing)
    {
        var column = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = spacing };
        return (Around(column, padding), column);
    }

    /// <summary>A page whose boxes share the window height (Today, Schedule): the column is told the visible
    /// height on every resize.</summary>
    public static (ScrollViewer scroller, FitColumn column) FitFrame()
    {
        var padding = new Thickness(28, 8, 28, 12);
        var column = new FitColumn { HorizontalAlignment = HorizontalAlignment.Left };
        var scroller = Around(column, padding);
        scroller.SizeChanged += (_, e) => column.ViewportHeight = e.NewSize.Height - padding.Top - padding.Bottom;
        return (scroller, column);
    }

    // The gap around the page is on a wrapper, not ScrollViewer.Padding: Avalonia leaves that padding
    // out of the scroll range, so every page stopped short of its end (2026-11-29).
    private static ScrollViewer Around(Control column, Thickness padding) =>
        new() { Content = new Border { Padding = padding, Child = column } };

    /// <summary>One line: page title, subtitle beside it, an optional button at the right.</summary>
    public static Grid TitleLine(string title, TextBlock subtitle, Button? action = null)
    {
        var line = new Grid { Margin = new Thickness(0, 4, 0, 6), ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        line.Children.Add(Ui.Title(title));
        subtitle.Foreground = Ui.Secondary;
        subtitle.VerticalAlignment = VerticalAlignment.Bottom;
        subtitle.Margin = new Thickness(12, 0, 12, 5);
        subtitle.TextTrimming = TextTrimming.CharacterEllipsis;
        Grid.SetColumn(subtitle, 1);
        line.Children.Add(subtitle);
        if (action != null)
        {
            action.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(action, 2);
            line.Children.Add(action);
        }
        return line;
    }
}

public sealed partial class TodayPage
{
    private ScrollViewer RootScroller = null!;
    private FitColumn ContentColumn = null!;
    private TextBlock Subtitle = null!;
    private InfoBar OverdueBar = null!;
    private Button ReplanButton = null!;
    private InfoBar SaveErrorBar = null!;
    private TextBlock TickTickMeta = null!;
    private StackPanel TickTickHost = null!;
    // Everything the page rebuilds on each Render() goes above this one; TickTick stays last.
    private Control TickTickHeader = null!;

    private void InitializeComponent()
    {
        var (scroller, col) = Shell.FitFrame();
        RootScroller = scroller; ContentColumn = col;
        Subtitle = new TextBlock();
        var review = new Button { Content = "Evening review" };
        review.Click += Review_Click;
        ReplanButton = new Button { Content = "Replan all overdue…" };
        ReplanButton.Click += Replan_Click;
        OverdueBar = new InfoBar
        {
            Severity = InfoBarSeverity.Warning, IsOpen = false, IsClosable = false,
            Padding = new Thickness(14, 5), ActionButton = ReplanButton,
        };
        SaveErrorBar = Shell.SaveError(0);
        SaveErrorBar.Margin = new Thickness(0, 6, 0, 0);
        TickTickMeta = new TextBlock { Foreground = Ui.Muted };
        TickTickHost = new StackPanel();
        var tickBox = new ScrollBox(TickTickHost);
        TickTickHeader = Band.Header("My Tasks  ·  TickTick", TickTickMeta, tickBox,
            "My Tasks, TickTick", TickTickBand, _closed);
        foreach (var c in new Control[] { Shell.TitleLine("Today", Subtitle, review), OverdueBar, SaveErrorBar,
                     TickTickHeader, tickBox })
            col.Children.Add(c);
        _fixedTop = 3;
        scroller.SizeChanged += (s, e) => RootScroller_SizeChanged(s!, e);
        Content = scroller;
    }
}

public sealed partial class SchedulePage
{
    private ScrollViewer Scroller = null!;
    private FitColumn ContentColumn = null!;
    private TextBlock Subtitle = null!;
    private InfoBar SaveErrorBar = null!;
    private int _fixedTop;

    private void InitializeComponent()
    {
        var (scroller, col) = Shell.FitFrame();
        Scroller = scroller; ContentColumn = col;
        Subtitle = new TextBlock();
        SaveErrorBar = Shell.SaveError(0);
        foreach (var c in new Control[] { Shell.TitleLine("Schedule", Subtitle), SaveErrorBar })
            col.Children.Add(c);
        _fixedTop = col.Children.Count;
        scroller.SizeChanged += (s, e) => Scroller_SizeChanged(s!, e);
        Content = scroller;
    }
}

public sealed partial class PlansPage
{
    private ScrollViewer RootScroller = null!;
    private StackPanel ContentColumn = null!;
    private Button AddButton = null!;
    private InfoBar LoadErrorBar = null!;
    private InfoBar SaveErrorBar = null!;
    private StackPanel ActiveList = null!;
    private StackPanel QueuedList = null!;
    private StackPanel ArchivedList = null!;

    private void InitializeComponent()
    {
        var (scroller, col) = Shell.Frame(new Thickness(28, 8, 28, 28), 0);
        RootScroller = scroller; ContentColumn = col;
        var header = new Grid { Margin = new Thickness(0, 8, 0, 16), ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        header.Children.Add(Ui.Title("Plans"));
        AddButton = new Button { Content = "+ Add Plan" };
        AddButton.Classes.Add("accent");
        Grid.SetColumn(AddButton, 1);
        AddButton.Click += Add_Click;
        header.Children.Add(AddButton);
        LoadErrorBar = new InfoBar { Severity = InfoBarSeverity.Warning, IsClosable = true, Margin = new Thickness(0, 0, 0, 12) };
        SaveErrorBar = Shell.SaveError(12);
        ActiveList = new StackPanel { Spacing = 10 };
        QueuedList = new StackPanel { Spacing = 6 };
        ArchivedList = new StackPanel { Spacing = 6 };
        foreach (var c in new Control[] { header, LoadErrorBar, SaveErrorBar, ActiveList,
                     Shell.SectionLabel("QUEUED IDEAS"), QueuedList, Shell.SectionLabel("ARCHIVED"), ArchivedList })
            col.Children.Add(c);
        scroller.SizeChanged += (s, e) => RootScroller_SizeChanged(s!, e);
        Content = scroller;
    }
}

public sealed partial class ReportsPage
{
    private ScrollViewer RootScroller = null!;
    private StackPanel ContentColumn = null!;
    private MenuFlyoutItem ExportCsvItem = null!;
    private InfoBar SaveErrorBar = null!;
    private RadioButtons PeriodBar = null!;
    private StackPanel Body = null!;

    private void InitializeComponent()
    {
        var (scroller, col) = Shell.Frame(new Thickness(28, 8, 28, 28), 0);
        RootScroller = scroller; ContentColumn = col;
        var header = new Grid { Margin = new Thickness(0, 8, 0, 10) };
        header.Children.Add(Ui.Title("Reports"));
        var html = new MenuFlyoutItem { Text = "HTML report (week)" };
        html.Click += ExportHtml_Click;
        ExportCsvItem = new MenuFlyoutItem { Text = "CSV (this period)" };
        ExportCsvItem.Click += ExportCsv_Click;
        var flyout = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedRight };
        flyout.Items.Add(html);
        flyout.Items.Add(ExportCsvItem);
        header.Children.Add(new DropDownButton
        {
            Content = "Export", Flyout = flyout,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
        });
        SaveErrorBar = Shell.SaveError(8);
        PeriodBar = new RadioButtons { MaxColumns = 4, Margin = new Thickness(0, 0, 0, 4) };
        Body = new StackPanel();
        foreach (var c in new Control[] { header, SaveErrorBar, PeriodBar, Body })
            col.Children.Add(c);
        scroller.SizeChanged += (s, e) => RootScroller_SizeChanged(s!, e);
        Content = scroller;
    }
}
