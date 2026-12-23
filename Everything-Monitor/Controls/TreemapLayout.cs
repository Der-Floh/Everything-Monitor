using System.Windows;

namespace EverythingMonitor.Controls;

/// <summary>Divides an area into rectangles that are as large as their weights and as close to squares as possible.</summary>
internal static class TreemapLayout
{
    public static IReadOnlyList<Rect> Divide(Rect area, IReadOnlyList<double> weights)
    {
        List<Rect> tiles = [];
        var wholeWeight = weights.Sum();
        if (wholeWeight <= 0)
            return tiles;

        var areaPerWeight = area.Width * area.Height / wholeWeight;
        while (tiles.Count < weights.Count && area.Width > 0 && area.Height > 0)
        {
            var row = TakeRow([.. weights.Skip(tiles.Count).Select(weight => weight * areaPerWeight)], Math.Min(area.Width, area.Height));
            tiles.AddRange(PlaceRow(row, ref area));
        }

        return tiles;
    }

    /// <summary>Takes tiles for as long as the least square one doesn't get worse.</summary>
    private static IReadOnlyList<double> TakeRow(IReadOnlyList<double> sizes, double length)
    {
        var count = 1;
        while (count < sizes.Count && WorstRatio(sizes, count + 1, length) <= WorstRatio(sizes, count, length))
            count++;
        return [.. sizes.Take(count)];
    }

    private static double WorstRatio(IReadOnlyList<double> sizes, int count, double length)
    {
        var row = sizes.Take(count).ToList();
        var thickness = row.Sum() / length;
        return row.Max(size => Math.Max(thickness * thickness / size, size / (thickness * thickness)));
    }

    private static IReadOnlyList<Rect> PlaceRow(IReadOnlyList<double> row, ref Rect area)
    {
        List<Rect> tiles = [];
        var isVertical = area.Width >= area.Height;
        var thickness = row.Sum() / (isVertical ? area.Height : area.Width);
        var position = 0d;
        foreach (var size in row)
        {
            var length = size / thickness;
            tiles.Add(isVertical ? new Rect(area.Left, area.Top + position, thickness, length) : new Rect(area.Left + position, area.Top, length, thickness));
            position += length;
        }

        area = isVertical
            ? new Rect(area.Left + thickness, area.Top, Math.Max(0, area.Width - thickness), area.Height)
            : new Rect(area.Left, area.Top + thickness, area.Width, Math.Max(0, area.Height - thickness));
        return tiles;
    }
}
