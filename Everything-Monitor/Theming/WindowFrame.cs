using System.Runtime.InteropServices;

namespace EverythingMonitor.Theming;

internal static class WindowFrame
{
    private const int FirstWindows11Build = 22000;
    private const int FirstBuildWithMica = 22621;
    private const int DarkModeAttribute = 20;
    private const int CornerAttribute = 33;
    private const int BackdropAttribute = 38;
    private const int RoundCorners = 2;
    private const int NoBackdrop = 1;
    private const int MicaBackdrop = 2;
    private const int StyleIndex = -16;
    private const int SystemMenuStyle = 0x80000;

    private static readonly int WindowsBuild = Environment.OSVersion.Version.Build;

    public static bool IsWindows11 { get; } = WindowsBuild >= FirstWindows11Build;

    public static bool SupportsMica { get; } = WindowsBuild >= FirstBuildWithMica;

    public static void Apply(IntPtr window, bool isDark, bool useMica)
    {
        SetAttribute(window, DarkModeAttribute, isDark ? 1 : 0);
        SetAttribute(window, CornerAttribute, RoundCorners);
        SetAttribute(window, BackdropAttribute, useMica ? MicaBackdrop : NoBackdrop);
    }

    /// <summary>
    /// Keeps Windows from drawing its own caption buttons, which would show through a Mica title bar. They go away
    /// with the system menu style; the menu itself stays available because it's created before that.
    /// </summary>
    public static void HideNativeCaptionButtons(IntPtr window)
    {
        GetSystemMenu(window, revert: false);
        SetWindowLong(window, StyleIndex, GetWindowLong(window, StyleIndex) & ~SystemMenuStyle);
    }

    private static void SetAttribute(IntPtr window, int attribute, int value) => DwmSetWindowAttribute(window, attribute, ref value, sizeof(int));

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    [DllImport("user32.dll")]
    private static extern IntPtr GetSystemMenu(IntPtr window, [MarshalAs(UnmanagedType.Bool)] bool revert);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong(IntPtr window, int index, int value);
}
