namespace Planillium.App.Pages;

// Today and Schedule fit one window (user, 2026-11-30): every plan is a foldable band with its own scroll
// box, and the boxes share whatever height the fixed rows (title, banners, band headers) leave over.

/// <summary>A page column that hands its spare height to its <see cref="ScrollBox"/> children. A box whose
/// list is short takes only what it needs; the others share the rest equally, never below
/// <see cref="MinBox"/>. When even that does not fit, the column is taller than the window and the page
/// itself scrolls.</summary>
internal sealed class FitColumn : Panel
{
    public const double MinBox = 96;
    private double _viewportHeight;
    private readonly Dictionary<Control, double> _heights = new();

    /// <summary>Height visible in the page's ScrollViewer, set by the page when the window resizes.</summary>
    public double ViewportHeight
    {
        get => _viewportHeight;
        set { if (Math.Abs(value - _viewportHeight) < 0.5) return; _viewportHeight = value; InvalidateMeasure(); }
    }

    protected override Avalonia.Size MeasureOverride(Avalonia.Size availableSize)
    {
        _heights.Clear();
        var width = availableSize.Width;
        var boxes = new List<(ScrollBox Box, double Need)>();
        double used = 0, widest = 0;
        foreach (var child in Children)
        {
            // Hidden children are measured too: Avalonia gives them a zero size.
            child.Measure(new Avalonia.Size(width, double.PositiveInfinity));
            widest = Math.Max(widest, child.DesiredSize.Width);
            if (child is ScrollBox box && box.IsVisible) boxes.Add((box, box.DesiredSize.Height));
            else
            {
                _heights[child] = child.DesiredSize.Height;
                used += child.DesiredSize.Height;
            }
        }

        var open = new List<(ScrollBox Box, double Need)>(boxes);
        var room = ViewportHeight - used;
        while (open.Count > 0)
        {
            var share = Math.Max(MinBox, Math.Floor(room / open.Count));
            var small = open.Where(o => o.Need <= share).ToList();
            if (small.Count == 0)
            {
                foreach (var o in open) _heights[o.Box] = share;
                break;
            }
            foreach (var o in small) { _heights[o.Box] = o.Need; room -= o.Need; }
            open.RemoveAll(o => o.Need <= share);
        }

        foreach (var (box, _) in boxes)
        {
            box.Measure(new Avalonia.Size(width, _heights[box]));
            used += _heights[box];
        }
        return new Avalonia.Size(double.IsInfinity(width) ? widest : width, used);
    }

    protected override Avalonia.Size ArrangeOverride(Avalonia.Size finalSize)
    {
        double y = 0;
        foreach (var child in Children)
        {
            var h = _heights.GetValueOrDefault(child);
            child.Arrange(new Rect(0, y, finalSize.Width, h));
            y += h;
        }
        return finalSize;
    }
}

/// <summary>The card around one band's list: its own vertical scroll bar, height set by <see cref="FitColumn"/>.</summary>
internal sealed class ScrollBox : Border
{
    public ScrollViewer Scroller { get; }

    public ScrollBox(Control content)
    {
        Scroller = new ScrollViewer
        {
            Content = content,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        Child = Scroller;
        Background = Ui.Brush("CardBackgroundFillColorDefaultBrush");
        BorderBrush = Ui.Brush("CardStrokeColorDefaultBrush");
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(8);
        ClipToBounds = true;
        // A list that grows inside a box already at its full height (a note editor opening, TickTick
        // arriving) does not change the box's own size, so the column has to be told to share again.
        content.SizeChanged += (_, _) => { InvalidateMeasure(); (Parent as Control)?.InvalidateMeasure(); };
    }

    /// <summary>Runs once, after the box first has a real height: a folded box has none until opened, and
    /// a scroll position set before that is thrown away.</summary>
    public void WhenLaidOut(Action action)
    {
        void Handler(object? sender, EventArgs e)
        {
            if (!IsEffectivelyVisible || Scroller.Viewport.Height <= 0 || Scroller.Extent.Height <= 0) return;
            Scroller.LayoutUpdated -= Handler;
            // Posted: moving the scroll position from inside a layout pass is not reliable.
            Avalonia.Threading.Dispatcher.UIThread.Post(action, Avalonia.Threading.DispatcherPriority.Loaded);
        }
        Scroller.LayoutUpdated += Handler;
    }
}

/// <summary>A place for one item of a long list: an empty block of the expected height until the box is
/// scrolled near it, then the real control. Building every day of a long plan at once took seconds.</summary>
internal sealed class LazyItem : Decorator
{
    /// <summary>How far outside the visible area an item is built ahead of time.</summary>
    private const double Ahead = 300;
    private Func<Control>? _build;

    public LazyItem(Func<Control> build, double expectedHeight)
    {
        _build = build;
        Height = expectedHeight;
        EffectiveViewportChanged += (_, e) =>
        {
            var view = e.EffectiveViewport;
            if (view.Height > 0 && view.Bottom + Ahead >= 0 && view.Y - Ahead <= Bounds.Height) Build();
        };
    }

    // A day drawn above the visible area can be taller than expected. Registered as an anchor candidate,
    // the item at the top of the view stays still: the scroll viewer moves its offset by the difference.
    private Avalonia.Controls.IScrollAnchorProvider? _anchoring;

    protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _anchoring = Avalonia.VisualTree.VisualExtensions
            .FindAncestorOfType<Avalonia.Controls.Presenters.ScrollContentPresenter>(this);
        _anchoring?.RegisterAnchorCandidate(this);
    }

    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        _anchoring?.UnregisterAnchorCandidate(this);
        _anchoring = null;
        base.OnDetachedFromVisualTree(e);
    }

    public void Build()
    {
        if (_build is not { } build) return;
        _build = null;
        Child = build();
        Height = double.NaN;
    }
}

internal static class Band
{
    /// <summary>The one-line clickable header of a band. Click, Enter or Space folds and unfolds
    /// <paramref name="box"/> and keeps <paramref name="closed"/> in step.</summary>
    public static Button Header(string title, TextBlock? meta, ScrollBox box, string name, string key,
        HashSet<string> closed)
    {
        var chevron = new TextBlock
        {
            FontSize = 11, Width = 16, VerticalAlignment = VerticalAlignment.Center, Foreground = Ui.Secondary,
        };
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        row.Children.Add(chevron);
        var text = new TextBlock
        {
            Text = title, FontSize = 16, FontWeight = FontWeight.SemiBold,
            TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(text, 1);
        row.Children.Add(text);
        if (meta != null)
        {
            meta.FontSize = 12;
            meta.VerticalAlignment = VerticalAlignment.Center;
            meta.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(meta, 2);
            row.Children.Add(meta);
        }
        var header = new Button
        {
            Content = row, HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(2, 4),
            Margin = new Thickness(0, 6, 0, 2), Background = Brushes.Transparent, BorderThickness = new Thickness(0),
        };
        Avalonia.Automation.AutomationProperties.SetHelpText(header, "Press Enter or Space to expand or collapse.");

        void Show()
        {
            var shut = closed.Contains(key);
            box.IsVisible = !shut;
            chevron.Text = shut ? "▶" : "▼";
            Ui.Name(header, $"{name}, {(shut ? "collapsed" : "expanded")}");
        }
        header.Click += (_, _) =>
        {
            if (!closed.Remove(key)) closed.Add(key);
            Show();
        };
        Show();
        return header;
    }

    /// <summary>1 px line between two rows of a list.</summary>
    public static Border Divider() => new() { Height = 1, Background = Ui.Brush("DividerStrokeColorDefaultBrush") };
}
