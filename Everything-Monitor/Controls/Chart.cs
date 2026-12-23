using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace EverythingMonitor.Controls;

/// <summary>Draws the axes of a chart over time and, under the mouse, what its data says for that moment.</summary>
internal abstract class Chart : FrameworkElement
{
    private const double LabelSize = 12;
    private const double SpaceForLabels = 24;
    private const double LabelGap = 8;
    private const double HintPadding = 8;
    private const double HintRadius = 4;

    public static readonly DependencyProperty FillProperty = Register<Brush?>(nameof(Fill), typeof(Chart), null);
    public static readonly DependencyProperty SecondFillProperty = Register<Brush?>(nameof(SecondFill), typeof(Chart), null);
    public static readonly DependencyProperty GridBrushProperty = Register<Brush?>(nameof(GridBrush), typeof(Chart), null);
    public static readonly DependencyProperty LabelBrushProperty = Register<Brush?>(nameof(LabelBrush), typeof(Chart), null);
    public static readonly DependencyProperty HintBackgroundProperty = Register<Brush?>(nameof(HintBackground), typeof(Chart), null);
    public static readonly DependencyProperty HintForegroundProperty = Register<Brush?>(nameof(HintForeground), typeof(Chart), null);

    private Point? _mouse;

    protected Chart()
    {
        SetResourceReference(StyleProperty, typeof(Chart));
    }

    public Brush? Fill
    {
        get => (Brush?)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public Brush? SecondFill
    {
        get => (Brush?)GetValue(SecondFillProperty);
        set => SetValue(SecondFillProperty, value);
    }

    public Brush? GridBrush
    {
        get => (Brush?)GetValue(GridBrushProperty);
        set => SetValue(GridBrushProperty, value);
    }

    public Brush? LabelBrush
    {
        get => (Brush?)GetValue(LabelBrushProperty);
        set => SetValue(LabelBrushProperty, value);
    }

    public Brush? HintBackground
    {
        get => (Brush?)GetValue(HintBackgroundProperty);
        set => SetValue(HintBackgroundProperty, value);
    }

    public Brush? HintForeground
    {
        get => (Brush?)GetValue(HintForegroundProperty);
        set => SetValue(HintForegroundProperty, value);
    }

    protected abstract double Largest { get; }

    protected abstract DateTime Start { get; }

    protected abstract DateTime End { get; }

    protected abstract string FormatValue(double value);

    protected abstract void DrawData(DrawingContext drawingContext, Rect plot, double top);

    /// <summary>Marks what's under the mouse.</summary>
    /// <returns>What to say about it, and where it is.</returns>
    protected abstract (string Text, double X)? DrawHint(DrawingContext drawingContext, Rect plot, double top, double mouseX);

    protected static DependencyProperty Register<T>(string name, Type owner, T defaultValue) =>
        DependencyProperty.Register(name, typeof(T), owner, new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));

    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _mouse = e.GetPosition(this);
        InvalidateVisual();
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _mouse = null;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        // Only what's drawn gets the mouse, so the space around the data has to be drawn as well.
        drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));

        var top = AxisScale.RoundUp(Largest);
        FormattedText[] valueLabels = [ToText(FormatValue(top)), ToText(FormatValue(top / 2)), ToText("0")];
        var left = valueLabels.Max(label => label.Width) + LabelGap;
        if (ActualWidth <= left || ActualHeight <= SpaceForLabels + LabelSize)
            return;

        var plot = new Rect(left, LabelSize / 2, ActualWidth - left, ActualHeight - SpaceForLabels - LabelSize / 2);
        for (var i = 0; i < valueLabels.Length; i++)
        {
            var y = plot.Top + plot.Height * i / (valueLabels.Length - 1);
            DrawLine(drawingContext, GridBrush, new Point(plot.Left, y), new Point(plot.Right, y));
            drawingContext.DrawText(valueLabels[i], new Point(left - LabelGap - valueLabels[i].Width, y - valueLabels[i].Height / 2));
        }

        DateTime[] times = [Start, Start + TimeSpan.FromTicks((End - Start).Ticks / 2), End];
        for (var i = 0; i < times.Length; i++)
        {
            var label = ToText(times[i].ToString("t", CultureInfo.CurrentCulture));
            var position = (double)i / (times.Length - 1);
            drawingContext.DrawText(label, new Point(plot.Left + (plot.Width - label.Width) * position, ActualHeight - label.Height));
        }

        DrawData(drawingContext, plot, top);
        if (_mouse is { } mouse && mouse.X >= plot.Left && DrawHint(drawingContext, plot, top, mouse.X) is { } hint)
            DrawHintText(drawingContext, plot, ToText(hint.Text, HintForeground), hint.X);
    }

    /// <summary>Draws a line that's exactly one pixel wide.</summary>
    protected static void DrawLine(DrawingContext drawingContext, Brush? brush, Point from, Point to)
    {
        var guidelines = new GuidelineSet([from.X - 0.5, to.X + 0.5], [from.Y - 0.5, to.Y + 0.5]);
        drawingContext.PushGuidelineSet(guidelines);
        drawingContext.DrawLine(new Pen(brush, 1), from, to);
        drawingContext.Pop();
    }

    private void DrawHintText(DrawingContext drawingContext, Rect plot, FormattedText text, double x)
    {
        var width = text.Width + HintPadding * 2;
        var left = Math.Max(plot.Left, Math.Min(plot.Right - width, x - width / 2));
        drawingContext.DrawRoundedRectangle(HintBackground, new Pen(GridBrush, 1), new Rect(left, plot.Top, width, text.Height + HintPadding), HintRadius, HintRadius);
        drawingContext.DrawText(text, new Point(left + HintPadding, plot.Top + HintPadding / 2));
    }

    private FormattedText ToText(string text) => ToText(text, LabelBrush);

    private FormattedText ToText(string text, Brush? brush)
    {
        var typeface = new Typeface(TextElement.GetFontFamily(this), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, LabelSize, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
    }
}
