namespace EverythingMonitor.Controls;

/// <param name="Content">What the tile stands for, or nothing if it can't be selected.</param>
internal sealed record TreemapTile(string Name, string Value, string ToolTip, double Weight, bool IsHighlighted, bool IsTicked, object? Content);
