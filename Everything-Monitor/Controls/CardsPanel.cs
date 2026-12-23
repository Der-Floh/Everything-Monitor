using System.Windows;
using System.Windows.Controls;

namespace EverythingMonitor.Controls;

/// <summary>Puts as many equally wide cards next to each other as there's space for, and makes those in a row equally high.</summary>
internal sealed class CardsPanel : Panel
{
    public static readonly DependencyProperty SmallestCardProperty =
        DependencyProperty.Register(nameof(SmallestCard), typeof(double), typeof(CardsPanel), new FrameworkPropertyMetadata(300d, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public double SmallestCard
    {
        get => (double)GetValue(SmallestCardProperty);
        set => SetValue(SmallestCardProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var card = new Size(availableSize.Width / ColumnsFor(availableSize.Width), double.PositiveInfinity);
        foreach (UIElement child in InternalChildren)
            child.Measure(card);
        return new Size(availableSize.Width, RowsFor(availableSize.Width).Sum(HeightOf));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = finalSize.Width / ColumnsFor(finalSize.Width);
        var top = 0d;
        foreach (var row in RowsFor(finalSize.Width))
        {
            var height = HeightOf(row);
            for (var column = 0; column < row.Count; column++)
                row[column].Arrange(new Rect(width * column, top, width, height));
            top += height;
        }

        return finalSize;
    }

    private int ColumnsFor(double width) => Math.Max(1, (int)(width / SmallestCard));

    private IEnumerable<IReadOnlyList<UIElement>> RowsFor(double width)
    {
        var columns = ColumnsFor(width);
        return InternalChildren.Cast<UIElement>().Select((child, index) => (child, row: index / columns)).GroupBy(entry => entry.row, entry => entry.child).Select(row => row.ToList());
    }

    private static double HeightOf(IReadOnlyList<UIElement> row) => row.Max(child => child.DesiredSize.Height);
}
