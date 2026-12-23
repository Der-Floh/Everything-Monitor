using System.Windows;
using System.Windows.Media;

namespace EverythingMonitor.Controls;

/// <summary>One column per minute with the number of changes.</summary>
internal sealed class UpdatesChart : Chart
{
    private const double SmallestScale = 10;
    private const double ShareOfGap = 0.14;
    private const double Radius = 3;

    public static readonly DependencyProperty UpdatesProperty = Register<IReadOnlyList<int>>(nameof(Updates), typeof(UpdatesChart), []);

    public static readonly DependencyProperty LastMinuteProperty = Register(nameof(LastMinute), typeof(UpdatesChart), default(DateTime));

    /// <summary>From the oldest minute to the current one.</summary>
    public IReadOnlyList<int> Updates
    {
        get => (IReadOnlyList<int>)GetValue(UpdatesProperty);
        set => SetValue(UpdatesProperty, value);
    }

    public DateTime LastMinute
    {
        get => (DateTime)GetValue(LastMinuteProperty);
        set => SetValue(LastMinuteProperty, value);
    }

    protected override double Largest => Math.Max(SmallestScale, Updates.DefaultIfEmpty().Max());

    protected override DateTime Start => LastMinute == default ? LastMinute : MinuteAt(0);

    protected override DateTime End => LastMinute;

    protected override string FormatValue(double value) => value.ToString("N0");

    protected override void DrawData(DrawingContext drawingContext, Rect plot, double top)
    {
        for (var i = 0; i < Updates.Count; i++)
            DrawColumn(drawingContext, Fill, ColumnAt(i, plot, top), plot);
    }

    protected override (string Text, double X)? DrawHint(DrawingContext drawingContext, Rect plot, double top, double mouseX)
    {
        var index = (int)((mouseX - plot.Left) / plot.Width * Updates.Count);
        if (index < 0 || index >= Updates.Count)
            return null;

        var column = ColumnAt(index, plot, top);
        DrawColumn(drawingContext, SecondFill, column, plot);
        return ($"{MinuteAt(index):t}  ·  {Updates[index]:N0} {(Updates[index] == 1 ? "update" : "updates")}", column.Left + column.Width / 2);
    }

    private DateTime MinuteAt(int index) => LastMinute.AddMinutes(index - Updates.Count + 1);

    private Rect ColumnAt(int index, Rect plot, double top)
    {
        var width = plot.Width / Updates.Count;
        var height = plot.Height * Updates[index] / top;
        return new Rect(plot.Left + width * (index + ShareOfGap / 2), plot.Bottom - height, width * (1 - ShareOfGap), height);
    }

    private static void DrawColumn(DrawingContext drawingContext, Brush? brush, Rect column, Rect plot)
    {
        if (column.Height <= 0)
            return;

        // Only the upper corners are round, so the lower ones are drawn below the axis and cut off.
        drawingContext.PushClip(new RectangleGeometry(plot));
        drawingContext.DrawRoundedRectangle(brush, null, new Rect(column.Left, column.Top, column.Width, column.Height + Radius), Radius, Radius);
        drawingContext.Pop();
    }
}
