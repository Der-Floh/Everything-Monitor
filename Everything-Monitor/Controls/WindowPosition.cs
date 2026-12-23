using System.Runtime.InteropServices;

namespace EverythingMonitor.Controls;

internal static class WindowPosition
{
    private const uint KeepSize = 0x1;
    private const uint KeepOrder = 0x4;
    private const uint KeepInactive = 0x10;

    /// <summary>Moves a window that has grown beyond the edge of its screen back into view.</summary>
    public static void MoveIntoView(IntPtr window)
    {
        GetWindowRect(window, out var bounds);
        var screen = MaximizedBounds.MonitorOf(window).WorkArea;
        var left = Math.Max(screen.TopLeft.X, Math.Min(bounds.TopLeft.X, screen.BottomRight.X - (bounds.BottomRight.X - bounds.TopLeft.X)));
        var top = Math.Max(screen.TopLeft.Y, Math.Min(bounds.TopLeft.Y, screen.BottomRight.Y - (bounds.BottomRight.Y - bounds.TopLeft.Y)));
        SetWindowPos(window, IntPtr.Zero, left, top, 0, 0, KeepSize | KeepOrder | KeepInactive);
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr window, out MaximizedBounds.PixelRect bounds);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int left, int top, int width, int height, uint flags);
}
