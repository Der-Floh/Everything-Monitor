using System.Runtime.InteropServices;
using System.Windows;

using EverythingMonitor.Theming;

namespace EverythingMonitor.Controls;

/// <summary>
/// Handles the window messages that <see cref="System.Windows.Shell.WindowChrome"/> leaves open. Most of them are
/// about the maximize button: Windows 11 only opens its snap layouts over a button that counts as part of the window
/// frame, and WPF ignores the mouse there, so this class provides the button's look, click and cursor.
/// </summary>
internal sealed class TitleBarMessages(FluentWindow window, FrameworkElement titleBar, FrameworkElement captionButtons, CaptionButton maximizeButton, double resizeBorderWidth)
{
    private const int SetCursorMessage = 0x20;
    private const int WindowPositionChanged = 0x47;
    private const int NonClientCalculateSize = 0x83;
    private const int NonClientHitTest = 0x84;
    private const int NonClientMouseMove = 0xA0;
    private const int NonClientLeftButtonDown = 0xA1;
    private const int NonClientLeftButtonUp = 0xA2;
    private const int NonClientLeftButtonDoubleClick = 0xA3;
    private const int SystemCommand = 0x112;
    private const int NonClientMouseLeave = 0x2A2;

    private const int CaptionHit = 2;
    private const int MaximizeButtonHit = 9;
    private const int RightBorderHit = 11;
    private const int TopBorderHit = 12;
    private const int TopRightCornerHit = 14;

    private const int SystemCommandMask = 0xFFF0;
    private const int OpenMenuByKeyCommand = 0xF100;
    private const int RedrawWindow = 0x300;
    private const int HandCursorId = 32649;
    private const uint TrackLeave = 0x2;
    private const uint TrackNonClient = 0x10;

    public IntPtr Handle(IntPtr handle, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        switch (message)
        {
            // Some mouse drivers send positions left of or above the main screen in a way that makes WindowChrome throw.
            case NonClientHitTest when (int)(long)lParam != (long)lParam:
                handled = true;
                return SendMessage(handle, message, wParam, (IntPtr)(int)(long)lParam);
            case NonClientHitTest when HitTest(ToPoint(lParam)) is { } hit:
                handled = true;
                return (IntPtr)hit;
            case NonClientMouseMove:
                TrackMouse(handle, isOverMaximizeButton: (int)wParam == MaximizeButtonHit);
                break;
            case NonClientMouseLeave:
                TrackMouse(handle, isOverMaximizeButton: false);
                break;
            case NonClientLeftButtonDown or NonClientLeftButtonDoubleClick when (int)wParam == MaximizeButtonHit:
                maximizeButton.IsDown = true;
                handled = true;
                break;
            case NonClientLeftButtonUp when (int)wParam == MaximizeButtonHit:
                Click();
                handled = true;
                break;
            case SetCursorMessage when (short)(long)lParam == MaximizeButtonHit:
                SetCursor(LoadCursor(IntPtr.Zero, HandCursorId));
                handled = true;
                return (IntPtr)1;
            case SystemCommand when ((int)wParam & SystemCommandMask) == OpenMenuByKeyCommand && (int)lParam == ' ':
                ShowSystemMenu();
                handled = true;
                break;
            case NonClientCalculateSize when MaximizedBounds.TryMakeRoomForHiddenTaskbar(handle, lParam):
                handled = true;
                return wParam == IntPtr.Zero ? IntPtr.Zero : (IntPtr)RedrawWindow;
            case WindowPositionChanged:
                window.UpdateOffScreenMargin(handle);
                break;
        }

        return IntPtr.Zero;
    }

    private int? HitTest(Point screenPoint) => IsOver(captionButtons, screenPoint)
        ? ResizeBorderHit(window.PointFromScreen(screenPoint)) ?? MaximizeButtonHitOrNull(screenPoint)
        : MaximizedTitleBarHitOrNull(screenPoint);

    /// <summary>The caption buttons reach into the window's corner, so the border to resize the window by is cut out of them.</summary>
    private int? ResizeBorderHit(Point point)
    {
        if (window.WindowState == WindowState.Maximized)
            return null;

        var isOnTopBorder = point.Y < resizeBorderWidth;
        var isOnRightBorder = point.X >= window.ActualWidth - resizeBorderWidth;
        return (isOnTopBorder, isOnRightBorder) switch
        {
            (true, true) => TopRightCornerHit,
            (true, false) => TopBorderHit,
            (false, true) => RightBorderHit,
            (false, false) => null,
        };
    }

    private int? MaximizeButtonHitOrNull(Point screenPoint) => WindowFrame.IsWindows11 && IsOver(maximizeButton, screenPoint) ? MaximizeButtonHit : null;

    /// <summary>WindowChrome measures the title bar from the window's top edge, which is off-screen when it's maximized.</summary>
    private int? MaximizedTitleBarHitOrNull(Point screenPoint) => window.WindowState == WindowState.Maximized && IsOver(titleBar, screenPoint) ? CaptionHit : null;

    private void TrackMouse(IntPtr handle, bool isOverMaximizeButton)
    {
        if (isOverMaximizeButton && !maximizeButton.IsHot)
        {
            var leave = new MouseTracking { Size = Marshal.SizeOf<MouseTracking>(), Flags = TrackLeave | TrackNonClient, Window = handle };
            TrackMouseEvent(ref leave);
        }

        maximizeButton.IsHot = isOverMaximizeButton;
        maximizeButton.IsDown &= isOverMaximizeButton;
    }

    private void Click()
    {
        if (!maximizeButton.IsDown)
            return;

        maximizeButton.IsDown = false;
        maximizeButton.IsHot = false;
        window.ToggleMaximized();
    }

    private void ShowSystemMenu()
    {
        var belowTitleBar = window.PointToScreen(new Point(window.OffScreenMargin.Left, window.OffScreenMargin.Top + FluentWindow.TitleBarHeight * InterfaceScale.Factor));
        var toLogical = PresentationSource.FromVisual(window).CompositionTarget.TransformFromDevice;
        SystemCommands.ShowSystemMenu(window, toLogical.Transform(belowTitleBar));
    }

    private static bool IsOver(FrameworkElement element, Point screenPoint) =>
        element.IsVisible && new Rect(element.RenderSize).Contains(element.PointFromScreen(screenPoint));

    private static Point ToPoint(IntPtr position) => new((short)(long)position, (short)((long)position >> 16));

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool TrackMouseEvent(ref MouseTracking tracking);

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "LoadCursorW")]
    private static extern IntPtr LoadCursor(IntPtr module, nint name);

    [DllImport("user32.dll")]
    private static extern IntPtr SetCursor(IntPtr cursor);

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseTracking
    {
        public int Size;
        public uint Flags;
        public IntPtr Window;
        public uint HoverTime;
    }
}
