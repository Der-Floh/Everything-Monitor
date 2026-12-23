using System.Windows;
using System.Windows.Media;

using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Controls;

/// <summary>Two lines over the last minutes: the memory in use, and the part of it in RAM.</summary>
internal sealed class MemoryChart : Chart
{
    private const double LineWidth = 2;
    private const double MarkRadius = 4;

    public static readonly DependencyProperty SamplesProperty = Register<IReadOnlyList<ProcessUsage>>(nameof(Samples), typeof(MemoryChart), []);

    public static readonly DependencyProperty ShownTimeProperty = Register(nameof(ShownTime), typeof(MemoryChart), TimeSpan.FromMinutes(10));

    public IReadOnlyList<ProcessUsage> Samples
    {
        get => (IReadOnlyList<ProcessUsage>)GetValue(SamplesProperty);
        set => SetValue(SamplesProperty, value);
    }

    public TimeSpan ShownTime
    {
        get => (TimeSpan)GetValue(ShownTimeProperty);
        set => SetValue(ShownTimeProperty, value);
    }

    protected override double Largest => Samples.Select(sample => sample.InUse).DefaultIfEmpty(1).Max() / (double)Unit;

    protected override DateTime Start => End - ShownTime;

    protected override DateTime End => Samples.Count > 0 ? Samples[Samples.Count - 1].Time : DateTime.Now;

    private long Unit => Samples.Any(sample => sample.InUse >= ByteSize.Gigabyte) ? ByteSize.Gigabyte : ByteSize.Megabyte;

    protected override string FormatValue(double value) => ByteSize.Format((long)(value * Unit));

    protected override void DrawData(DrawingContext drawingContext, Rect plot, double top)
    {
        var topBytes = top * Unit;
        DrawValues(drawingContext, SecondFill, [.. Samples.Select(sample => PointOf(sample, sample.InRam, plot, topBytes))]);
        DrawValues(drawingContext, Fill, [.. Samples.Select(sample => PointOf(sample, sample.InUse, plot, topBytes))]);
    }

    protected override (string Text, double X)? DrawHint(DrawingContext drawingContext, Rect plot, double top, double mouseX)
    {
        if (Samples.Count == 0)
            return null;

        var topBytes = top * Unit;
        var nearest = Samples.OrderBy(sample => Math.Abs(PointOf(sample, 0, plot, topBytes).X - mouseX)).First();
        var inUse = PointOf(nearest, nearest.InUse, plot, topBytes);
        DrawLine(drawingContext, LabelBrush, new Point(inUse.X, plot.Top), new Point(inUse.X, plot.Bottom));
        drawingContext.DrawEllipse(SecondFill, null, PointOf(nearest, nearest.InRam, plot, topBytes), MarkRadius, MarkRadius);
        drawingContext.DrawEllipse(Fill, null, inUse, MarkRadius, MarkRadius);
        return ($"{nearest.Time:T}  ·  In use {ByteSize.Format(nearest.InUse)}  ·  In RAM {ByteSize.Format(nearest.InRam)}", inUse.X);
    }

    private static void DrawValues(DrawingContext drawingContext, Brush? brush, IReadOnlyList<Point> points)
    {
        if (points.Count == 0)
            return;

        var line = new StreamGeometry();
        using (var context = line.Open())
        {
            context.BeginFigure(points[0], isFilled: false, isClosed: false);
            context.PolyLineTo([.. points.Skip(1)], isStroked: true, isSmoothJoin: true);
        }

        drawingContext.DrawGeometry(null, new Pen(brush, LineWidth) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, line);
    }

    private Point PointOf(ProcessUsage sample, long value, Rect plot, double topBytes) => new(
        plot.Left + plot.Width * ((sample.Time - Start).TotalSeconds / ShownTime.TotalSeconds),
        plot.Bottom - plot.Height * (value / topBytes));
}
