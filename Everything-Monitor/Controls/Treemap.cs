using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace EverythingMonitor.Controls;

/// <summary>Shows how large things are compared to each other as areas.</summary>
internal sealed class Treemap : FrameworkElement
{
    private const double Gap = 2;
    private const double Radius = 4;
    private const double TextSize = 12;
    private const double LineHeight = 16;
    private const double TextMargin = 8;
    private const double TickSize = 18;
    private const double OutlineWidth = 1;
    private const double SelectionWidth = 2;
    private const string TickGlyph = "\uE73E";
    private static readonly Size SmallestWithText = new(56, 44);

    public static readonly DependencyProperty TilesProperty = Register<IReadOnlyList<TreemapTile>>(nameof(Tiles), []);
    public static readonly DependencyProperty SelectedContentProperty = Register<object?>(nameof(SelectedContent), null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
    public static readonly DependencyProperty TickCommandProperty = Register<ICommand?>(nameof(TickCommand), null);
    public static readonly DependencyProperty FillProperty = Register<Brush?>(nameof(Fill), null);
    public static readonly DependencyProperty OutlineProperty = Register<Brush?>(nameof(Outline), null);
    public static readonly DependencyProperty ForegroundProperty = Register<Brush?>(nameof(Foreground), null);
    public static readonly DependencyProperty HighlightProperty = Register<Brush?>(nameof(Highlight), null);
    public static readonly DependencyProperty HighlightForegroundProperty = Register<Brush?>(nameof(HighlightForeground), null);
    public static readonly DependencyProperty TickBrushProperty = Register<Brush?>(nameof(TickBrush), null);
    public static readonly DependencyProperty TickForegroundProperty = Register<Brush?>(nameof(TickForeground), null);
    public static readonly DependencyProperty SelectionBrushProperty = Register<Brush?>(nameof(SelectionBrush), null);
    public static readonly DependencyProperty GlyphFontProperty = Register<FontFamily?>(nameof(GlyphFont), null);

    private IReadOnlyList<Rect> _areas = [];

    public Treemap()
    {
        SetResourceReference(StyleProperty, typeof(Treemap));
    }

    public IReadOnlyList<TreemapTile> Tiles
    {
        get => (IReadOnlyList<TreemapTile>)GetValue(TilesProperty);
        set => SetValue(TilesProperty, value);
    }

    public object? SelectedContent
    {
        get => GetValue(SelectedContentProperty);
        set => SetValue(SelectedContentProperty, value);
    }

    /// <summary>Run by a double-click or the space bar for the selected tile.</summary>
    public ICommand? TickCommand
    {
        get => (ICommand?)GetValue(TickCommandProperty);
        set => SetValue(TickCommandProperty, value);
    }

    public Brush? Fill
    {
        get => (Brush?)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public Brush? Outline
    {
        get => (Brush?)GetValue(OutlineProperty);
        set => SetValue(OutlineProperty, value);
    }

    public Brush? Foreground
    {
        get => (Brush?)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public Brush? Highlight
    {
        get => (Brush?)GetValue(HighlightProperty);
        set => SetValue(HighlightProperty, value);
    }

    public Brush? HighlightForeground
    {
        get => (Brush?)GetValue(HighlightForegroundProperty);
        set => SetValue(HighlightForegroundProperty, value);
    }

    public Brush? TickBrush
    {
        get => (Brush?)GetValue(TickBrushProperty);
        set => SetValue(TickBrushProperty, value);
    }

    public Brush? TickForeground
    {
        get => (Brush?)GetValue(TickForegroundProperty);
        set => SetValue(TickForegroundProperty, value);
    }

    public Brush? SelectionBrush
    {
        get => (Brush?)GetValue(SelectionBrushProperty);
        set => SetValue(SelectionBrushProperty, value);
    }

    public FontFamily? GlyphFont
    {
        get => (FontFamily?)GetValue(GlyphFontProperty);
        set => SetValue(GlyphFontProperty, value);
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    protected override void OnRender(DrawingContext drawingContext)
    {
        drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        _areas = Tiles.Count > 0 ? TreemapLayout.Divide(new Rect(RenderSize), [.. Tiles.Select(tile => tile.Weight)]) : [];
        for (var i = 0; i < _areas.Count; i++)
            DrawTile(drawingContext, Tiles[i], _areas[i]);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        Focus();
        if (TileAt(e.GetPosition(this)) is not { Content: { } content })
            return;

        SelectedContent = content;
        if (e.ClickCount == 2)
            TickCommand?.Execute(null);
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var tile = TileAt(e.GetPosition(this));
        ToolTip = tile?.ToolTip;
        Cursor = tile?.Content is null ? null : Cursors.Hand;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.Key)
        {
            case Key.Right or Key.Down:
                Select(1);
                break;
            case Key.Left or Key.Up:
                Select(-1);
                break;
            case Key.Space:
                TickCommand?.Execute(null);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private static DependencyProperty Register<T>(string name, T defaultValue, FrameworkPropertyMetadataOptions options = FrameworkPropertyMetadataOptions.None) =>
        DependencyProperty.Register(name, typeof(T), typeof(Treemap), new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender | options));

    private void Select(int step)
    {
        var contents = Tiles.Select(tile => tile.Content).Where(content => content is not null).ToList();
        if (contents.Count > 0)
            SelectedContent = contents[Math.Max(0, Math.Min(contents.Count - 1, contents.IndexOf(SelectedContent) + step))];
    }

    private TreemapTile? TileAt(Point point)
    {
        for (var i = 0; i < _areas.Count; i++)
        {
            if (_areas[i].Contains(point))
                return Tiles[i];
        }

        return null;
    }

    private void DrawTile(DrawingContext drawingContext, TreemapTile tile, Rect area)
    {
        var plate = Shrink(area, Gap / 2);
        var foreground = tile.IsHighlighted ? HighlightForeground : Foreground;
        drawingContext.DrawRoundedRectangle(tile.IsHighlighted ? Highlight : Fill, null, plate, Radius, Radius);
        DrawFrame(drawingContext, Outline, OutlineWidth, plate);
        if (plate.Width >= SmallestWithText.Width && plate.Height >= SmallestWithText.Height)
        {
            DrawText(drawingContext, ToText(tile.Name, foreground, FontWeights.SemiBold), new Rect(plate.Left + TextMargin, plate.Top + 5, plate.Width - TextMargin * 2 - (tile.IsTicked ? TickSize : 0), LineHeight));
            DrawText(drawingContext, ToText(tile.Value, foreground, FontWeights.Normal), new Rect(plate.Left + TextMargin, plate.Top + 5 + LineHeight, plate.Width - TextMargin * 2, LineHeight));
        }

        if (tile.IsTicked)
            DrawTick(drawingContext, plate);
        if (tile.Content is not null && tile.Content == SelectedContent)
            DrawFrame(drawingContext, SelectionBrush, SelectionWidth, plate);
    }

    private static void DrawFrame(DrawingContext drawingContext, Brush? brush, double width, Rect plate) =>
        drawingContext.DrawRoundedRectangle(null, new Pen(brush, width), Shrink(plate, width / 2), Radius, Radius);

    private static void DrawText(DrawingContext drawingContext, FormattedText text, Rect area)
    {
        text.MaxTextWidth = area.Width;
        text.MaxLineCount = 1;
        text.Trimming = TextTrimming.CharacterEllipsis;
        drawingContext.PushClip(new RectangleGeometry(area));
        drawingContext.DrawText(text, area.TopLeft);
        drawingContext.Pop();
    }

    private void DrawTick(DrawingContext drawingContext, Rect plate)
    {
        var size = Math.Min(TickSize, Math.Min(plate.Width, plate.Height));
        var center = new Point(plate.Right - 4 - size / 2, plate.Top + 4 + size / 2);
        drawingContext.DrawEllipse(TickBrush, null, center, size / 2, size / 2);
        var tick = new FormattedText(TickGlyph, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(GlyphFont, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), size * 0.6, TickForeground, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        drawingContext.DrawText(tick, new Point(center.X - tick.Width / 2, center.Y - tick.Height / 2));
    }

    private FormattedText ToText(string text, Brush? brush, FontWeight weight) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(TextElement.GetFontFamily(this), FontStyles.Normal, weight, FontStretches.Normal), TextSize, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static Rect Shrink(Rect area, double margin) => new(area.Left + margin, area.Top + margin, Math.Max(0, area.Width - margin * 2), Math.Max(0, area.Height - margin * 2));
}
