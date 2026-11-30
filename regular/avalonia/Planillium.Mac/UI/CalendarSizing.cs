using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Planillium.Mac;

/// <summary>Fluent writes the calendar's minimum sizes (294 wide, 290 tall) and grey sheet straight into its
/// template, where a style cannot override them; the rest of the compact look is in CalendarStyles.axaml.</summary>
internal static class CalendarSizing
{
    private static bool _done;

    internal static void Register()
    {
        if (_done) return;
        _done = true;
        TemplatedControl.TemplateAppliedEvent.AddClassHandler<CalendarItem>((_, e) =>
        {
            var month = e.NameScope.Find<Grid>("PART_MonthView");
            var year = e.NameScope.Find<Grid>("PART_YearView");
            foreach (var view in new[] { month, year })
                if (view is not null) view.MinHeight = 216;
            if (year is not null) year.Background = null;   // grey behind the months and years
            // Weekday names are fixed at 12 by Fluent; give them the date box's 14 like the rest.
            if (month is not null)
                foreach (var day in month.Children.OfType<TextBlock>()) day.FontSize = 14;
            if (month?.Parent is Grid frame) frame.MinWidth = 244;
            // The grey sheet behind the days.
            if (e.NameScope.Find<Border>("BackgroundLayer") is { } sheet) sheet.IsVisible = false;
        });
    }
}
