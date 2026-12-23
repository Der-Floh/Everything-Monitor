using System.Windows.Media;

using Microsoft.Win32;

namespace EverythingMonitor.Theming;

internal static class WindowsColors
{
    private const string PersonalizeKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AccentKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Accent";
    private const int AccentShadeCount = 7;
    private const int BytesPerShade = 4;

    public static bool AppsUseDarkTheme => Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", null) is 0;

    /// <summary>The accent color with three lighter shades before it and three darker ones after it, or nothing if Windows has none.</summary>
    public static IReadOnlyList<Color> ReadAccentShades() =>
        Registry.GetValue(AccentKey, "AccentPalette", null) is byte[] { Length: >= AccentShadeCount * BytesPerShade } palette
            ? [.. Enumerable.Range(0, AccentShadeCount).Select(shade => shade * BytesPerShade).Select(start => Color.FromRgb(palette[start], palette[start + 1], palette[start + 2]))]
            : [];
}
