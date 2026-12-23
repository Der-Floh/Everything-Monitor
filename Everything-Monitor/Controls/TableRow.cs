using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace EverythingMonitor.Controls;

/// <summary>
/// Puts its children next to each other in columns, so that rows with the same <see cref="Columns"/> make a table.
/// It asks for no width of its own, because a virtualizing list would never let its rows get narrower again.
/// </summary>
internal sealed class TableRow : Panel
{
    private const string Remaining = "*";
    private static readonly char[] Separators = [' '];

    public static readonly DependencyProperty ColumnsProperty =
        DependencyProperty.Register(nameof(Columns), typeof(string), typeof(TableRow), new FrameworkPropertyMetadata(Remaining, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>The width of each column, separated by spaces. One like "2*" takes two parts of the space that's left.</summary>
    public string Columns
    {
        get => (string)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var widths = WidthsFor(availableSize.Width);
        var height = 0d;
        for (var i = 0; i < InternalChildren.Count; i++)
        {
            InternalChildren[i].Measure(new Size(widths[i], availableSize.Height));
            height = Math.Max(height, InternalChildren[i].DesiredSize.Height);
        }

        return new Size(0, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var widths = WidthsFor(finalSize.Width);
        var left = 0d;
        for (var i = 0; i < InternalChildren.Count; i++)
        {
            InternalChildren[i].Arrange(new Rect(left, 0, widths[i], finalSize.Height));
            left += widths[i];
        }

        return finalSize;
    }

    private double[] WidthsFor(double totalWidth)
    {
        var columns = Columns.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        var space = double.IsInfinity(totalWidth) ? 0 : Math.Max(0, totalWidth - columns.Where(column => !IsShared(column)).Sum(Parse));
        var parts = columns.Where(IsShared).Sum(PartsOf);
        return [.. columns.Select(column => IsShared(column) ? space * PartsOf(column) / parts : Parse(column))];
    }

    private static bool IsShared(string column) => column.EndsWith(Remaining, StringComparison.Ordinal);

    private static double PartsOf(string column) => column == Remaining ? 1 : Parse(column.Substring(0, column.Length - Remaining.Length));

    private static double Parse(string number) => double.Parse(number, CultureInfo.InvariantCulture);
}
