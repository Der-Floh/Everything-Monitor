using System.Windows;
using System.Windows.Media;

namespace EverythingMonitor.Controls;

/// <summary>A horizontal bar with up to three parts. Each share is a fraction of the whole width.</summary>
internal sealed class ShareBar : FrameworkElement
{
    private const double Gap = 2;

    public static readonly DependencyProperty ShareProperty = Register(nameof(Share), 0d);
    public static readonly DependencyProperty SecondShareProperty = Register(nameof(SecondShare), 0d);
    public static readonly DependencyProperty ThirdShareProperty = Register(nameof(ThirdShare), 0d);
    public static readonly DependencyProperty FillProperty = Register<Brush?>(nameof(Fill), null);
    public static readonly DependencyProperty SecondFillProperty = Register<Brush?>(nameof(SecondFill), null);
    public static readonly DependencyProperty ThirdFillProperty = Register<Brush?>(nameof(ThirdFill), null);
    public static readonly DependencyProperty TrackProperty = Register<Brush?>(nameof(Track), null);

    public double Share
    {
        get => (double)GetValue(ShareProperty);
        set => SetValue(ShareProperty, value);
    }

    public double SecondShare
    {
        get => (double)GetValue(SecondShareProperty);
        set => SetValue(SecondShareProperty, value);
    }

    public double ThirdShare
    {
        get => (double)GetValue(ThirdShareProperty);
        set => SetValue(ThirdShareProperty, value);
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

    public Brush? ThirdFill
    {
        get => (Brush?)GetValue(ThirdFillProperty);
        set => SetValue(ThirdFillProperty, value);
    }

    public Brush? Track
    {
        get => (Brush?)GetValue(TrackProperty);
        set => SetValue(TrackProperty, value);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        var parts = new[] { (Share, Fill), (Share: SecondShare, Fill: SecondFill), (Share: ThirdShare, Fill: ThirdFill) }.Where(part => part.Share > 0).ToList();
        var radius = ActualHeight / 2;
        if (Track is not null)
            drawingContext.DrawRoundedRectangle(Track, null, new Rect(RenderSize), radius, radius);

        var shares = parts.Sum(part => part.Share);
        var filled = new Rect(0, 0, Math.Max(ActualHeight, ActualWidth * Math.Min(1, shares)), ActualHeight);
        drawingContext.PushClip(new RectangleGeometry(filled, radius, radius));
        var left = 0d;
        foreach (var (share, fill) in parts)
        {
            var width = filled.Width * share / shares;
            drawingContext.DrawRectangle(fill, null, new Rect(left, 0, Math.Max(0, width - (left + width < filled.Width - 0.5 ? Gap : 0)), ActualHeight));
            left += width;
        }

        drawingContext.Pop();
    }

    private static DependencyProperty Register<T>(string name, T defaultValue) =>
        DependencyProperty.Register(name, typeof(T), typeof(ShareBar), new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));
}
