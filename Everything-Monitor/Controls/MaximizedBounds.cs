using System.Runtime.InteropServices;
using System.Windows;

namespace EverythingMonitor.Controls;

/// <summary>
/// Windows makes a maximized window a little larger than the screen, so that its borders are out of sight. In a window
/// whose content covers the borders, the edges of the content would be out of sight as well.
/// </summary>
internal static class MaximizedBounds
{
    private const uint NearestMonitor = 2;
    private const double DefaultDpi = 96;

    public static Thickness OffScreenMargin(IntPtr window)
    {
        if (!IsZoomed(window))
            return default;

        GetClientRect(window, out var content);
        ClientToScreen(window, ref content.TopLeft);
        ClientToScreen(window, ref content.BottomRight);
        var workArea = MonitorOf(window).WorkArea;
        var scale = GetDpiForWindow(window) / DefaultDpi;
        return new Thickness(
            Math.Max(0, workArea.TopLeft.X - content.TopLeft.X) / scale,
            Math.Max(0, workArea.TopLeft.Y - content.TopLeft.Y) / scale,
            Math.Max(0, content.BottomRight.X - workArea.BottomRight.X) / scale,
            Math.Max(0, content.BottomRight.Y - workArea.BottomRight.Y) / scale);
    }

    /// <summary>
    /// Leaves out the last row of pixels when a maximized window has the whole screen to itself. Windows takes a window
    /// that covers every pixel for a full-screen app and then doesn't let an automatically hidden taskbar slide in.
    /// </summary>
    public static bool TryMakeRoomForHiddenTaskbar(IntPtr window, IntPtr proposedBounds)
    {
        if (!IsZoomed(window))
            return false;

        var monitor = MonitorOf(window);
        if (!monitor.WorkArea.Equals(monitor.Area))
            return false;

        var bounds = Marshal.PtrToStructure<PixelRect>(proposedBounds);
        bounds.BottomRight.Y = monitor.Area.BottomRight.Y - 1;
        Marshal.StructureToPtr(bounds, proposedBounds, fDeleteOld: false);
        return true;
    }

    internal static MonitorInfo MonitorOf(IntPtr window)
    {
        var monitor = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        GetMonitorInfo(MonitorFromWindow(window, NearestMonitor), ref monitor);
        return monitor;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsZoomed(IntPtr window);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetClientRect(IntPtr window, out PixelRect rect);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ClientToScreen(IntPtr window, ref PixelPoint point);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr window);

    [StructLayout(LayoutKind.Sequential)]
    internal struct PixelPoint
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PixelRect
    {
        public PixelPoint TopLeft;
        public PixelPoint BottomRight;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct MonitorInfo
    {
        public int Size;
        public PixelRect Area;
        public PixelRect WorkArea;
        public uint Flags;
    }
}
