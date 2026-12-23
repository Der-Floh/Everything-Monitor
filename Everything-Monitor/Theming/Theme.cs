using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

using Microsoft.Win32;

using EverythingMonitor.Controls;

namespace EverythingMonitor.Theming;

/// <summary>
/// The Fluent package has a palette for light, dark and high contrast, but it neither switches between them nor uses
/// the accent color.
/// </summary>
internal static class Theme
{
    private const string PaletteUri = "/PresentationFramework.Fluent;component/Resources/Theme/{0}.xaml";
    private const string AccentTextKey = "TextOnAccentFillColorPrimaryBrush";
    private const int PaletteIndex = 0;

    /// <summary>The package's fixed accent shades, in the order of <see cref="WindowsColors.ReadAccentShades"/>.</summary>
    private static readonly Color[] PackageAccentShades =
    [
        Color.FromRgb(0x99, 0xCC, 0xFF),
        Color.FromRgb(0x66, 0xB2, 0xFF),
        Color.FromRgb(0x33, 0x99, 0xFF),
        Color.FromRgb(0x00, 0x78, 0xD7),
        Color.FromRgb(0x00, 0x5A, 0x9E),
        Color.FromRgb(0x00, 0x4C, 0x87),
        Color.FromRgb(0x00, 0x37, 0x66),
    ];

    private static IReadOnlyList<Color> _accentShades = [];
    private static bool _isHighContrast;

    public static bool IsDark { get; private set; }

    public static void Follow(Application application)
    {
        ReadWindowsTheme();
        ApplyPalette(application);
        SystemEvents.UserPreferenceChanged += (_, _) => application.Dispatcher.BeginInvoke(() => Refresh(application), DispatcherPriority.Background);
    }

    private static void Refresh(Application application)
    {
        var (wasDark, wasHighContrast, oldShades) = (IsDark, _isHighContrast, _accentShades);
        ReadWindowsTheme();
        var isUnchanged = IsDark == wasDark && !_isHighContrast && !wasHighContrast && _accentShades.SequenceEqual(oldShades);
        if (isUnchanged)
            return;

        ApplyPalette(application);
        foreach (var window in application.Windows.OfType<FluentWindow>())
            window.ApplyTheme();
    }

    private static void ReadWindowsTheme()
    {
        IsDark = WindowsColors.AppsUseDarkTheme;
        _isHighContrast = SystemParameters.HighContrast;
        _accentShades = _isHighContrast ? [.. PackageAccentShades.Select(_ => SystemColors.HighlightColor)] : WindowsColors.ReadAccentShades();
    }

    private static void ApplyPalette(Application application)
    {
        var name = _isHighContrast ? "HC" : IsDark ? "Dark" : "Light";
        var palette = new ResourceDictionary { Source = new Uri(string.Format(PaletteUri, name), UriKind.Relative) };
        if (_accentShades.Count > 0)
            UseWindowsAccent(palette);
        if (_isHighContrast)
            palette[AccentTextKey] = SystemColors.HighlightTextBrush;

        ChartColors.AddTo(palette, IsDark, _isHighContrast);
        application.Resources.MergedDictionaries[PaletteIndex] = palette;
    }

    private static void UseWindowsAccent(ResourceDictionary palette)
    {
        foreach (var key in palette.Keys.Cast<object>().ToList())
        {
            var brush = palette[key] switch
            {
                SolidColorBrush solid when IsPackageAccent(solid.Color) => WithWindowsAccent(solid),
                GradientBrush gradient when gradient.GradientStops.Any(stop => IsPackageAccent(stop.Color)) => WithWindowsAccent(gradient),
                _ => null,
            };
            brush?.Freeze();
            if (brush is not null)
                palette[key] = brush;
        }
    }

    private static Brush WithWindowsAccent(SolidColorBrush brush)
    {
        var recolored = brush.Clone();
        recolored.Color = ToWindowsAccent(recolored.Color);
        return recolored;
    }

    private static Brush WithWindowsAccent(GradientBrush brush)
    {
        var recolored = brush.Clone();
        foreach (var stop in recolored.GradientStops)
            stop.Color = ToWindowsAccent(stop.Color);
        return recolored;
    }

    private static bool IsPackageAccent(Color color) => PackageAccentShades.Contains(color);

    private static Color ToWindowsAccent(Color color) => IsPackageAccent(color) ? _accentShades[Array.IndexOf(PackageAccentShades, color)] : color;
}
