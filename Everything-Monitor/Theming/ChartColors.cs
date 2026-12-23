using System.Windows;
using System.Windows.Media;

namespace EverythingMonitor.Theming;

/// <summary>
/// Shades of the accent color for charts, bars and selected rows, which the Fluent package doesn't have.
/// In high contrast there are no shades, so an outline shows where something begins and ends.
/// </summary>
internal static class ChartColors
{
    private const string AccentKey = "AccentFillColorDefaultBrush";
    private const string StrongFillKey = "ControlStrongFillColorDefaultBrush";
    private const string LightAccentKey = "LightAccentBrush";
    private const string NeutralFillKey = "NeutralFillBrush";
    private const string OutlineKey = "OutlineBrush";
    private const string TrackKey = "TrackBrush";
    private const string SelectionKey = "SelectionBrush";
    private const string TileKey = "TileBrush";
    private const string TileTextKey = "TileTextBrush";
    private const string SuggestedTileKey = "SuggestedTileBrush";
    private const string SuggestedTileTextKey = "SuggestedTileTextBrush";

    private static readonly Color LightTile = Color.FromRgb(0xE0, 0xE4, 0xEB);
    private static readonly Color DarkTile = Color.FromRgb(0x3A, 0x3F, 0x48);

    public static void AddTo(ResourceDictionary palette, bool isDark, bool isHighContrast)
    {
        var accent = ((SolidColorBrush)palette[AccentKey]).Color;
        if (isHighContrast)
        {
            palette[LightAccentKey] = SystemColors.HotTrackBrush;
            palette[NeutralFillKey] = SystemColors.ControlTextBrush;
            palette[OutlineKey] = SystemColors.ControlTextBrush;
            palette[TrackKey] = SystemColors.ControlBrush;
            palette[SelectionKey] = SystemColors.ControlBrush;
            palette[TileKey] = SystemColors.ControlBrush;
            palette[TileTextKey] = SystemColors.ControlTextBrush;
            palette[SuggestedTileKey] = SystemColors.HighlightBrush;
            palette[SuggestedTileTextKey] = SystemColors.HighlightTextBrush;
            return;
        }

        var text = isDark ? Colors.White : Colors.Black;
        palette[LightAccentKey] = ToBrush(isDark ? Mix(accent, Colors.Black, 0.38) : Mix(accent, Colors.White, 0.42));
        palette[NeutralFillKey] = palette[StrongFillKey];
        palette[OutlineKey] = Brushes.Transparent;
        palette[TrackKey] = ToBrush(WithOpacity(accent, isDark ? 0.16 : 0.12));
        palette[SelectionKey] = ToBrush(WithOpacity(accent, isDark ? 0.14 : 0.10));
        palette[TileKey] = ToBrush(isDark ? DarkTile : LightTile);
        palette[TileTextKey] = ToBrush(text);
        palette[SuggestedTileKey] = ToBrush(isDark ? Mix(accent, Colors.Black, 0.52) : Mix(accent, Colors.White, 0.56));
        palette[SuggestedTileTextKey] = ToBrush(text);
    }

    private static Color WithOpacity(Color color, double opacity) => Color.FromArgb((byte)(byte.MaxValue * opacity), color.R, color.G, color.B);

    private static Color Mix(Color color, Color other, double share) => Color.FromRgb(Mix(color.R, other.R, share), Mix(color.G, other.G, share), Mix(color.B, other.B, share));

    private static byte Mix(byte value, byte other, double share) => (byte)(value + (other - value) * share);

    private static Brush ToBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
