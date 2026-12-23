using System.Windows;
using System.Windows.Controls;

namespace EverythingMonitor.Controls;

/// <summary>A text followed by a tag. Of several tags, longest first, it shows the first one that fits, and it only shortens the text if none does.</summary>
internal sealed class TaggedText : Panel
{
    private UIElement? _tag;

    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (UIElement child in InternalChildren)
            child.Measure(new Size(double.PositiveInfinity, availableSize.Height));

        var text = InternalChildren[0];
        var tags = InternalChildren.Cast<UIElement>().Skip(1).ToList();
        _tag = tags.FirstOrDefault(tag => text.DesiredSize.Width + tag.DesiredSize.Width <= availableSize.Width) ?? tags.Last();
        text.Measure(new Size(Math.Max(0, availableSize.Width - _tag.DesiredSize.Width), availableSize.Height));

        return new Size(text.DesiredSize.Width + _tag.DesiredSize.Width, Math.Max(text.DesiredSize.Height, _tag.DesiredSize.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var textWidth = InternalChildren[0].DesiredSize.Width;
        InternalChildren[0].Arrange(new Rect(0, 0, textWidth, finalSize.Height));
        foreach (var tag in InternalChildren.Cast<UIElement>().Skip(1))
            tag.Arrange(tag == _tag ? new Rect(textWidth, 0, tag.DesiredSize.Width, finalSize.Height) : default);

        return finalSize;
    }
}
