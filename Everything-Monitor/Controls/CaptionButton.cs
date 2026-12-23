using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace EverythingMonitor.Controls;

/// <summary>
/// A title bar button. Its look depends on <see cref="IsHot"/> and <see cref="IsDown"/> rather than on WPF's own mouse
/// state, because WPF doesn't see the mouse over a button that counts as part of the window frame.
/// </summary>
public sealed class CaptionButton : Button
{
    public static readonly DependencyProperty IsHotProperty =
        DependencyProperty.Register(nameof(IsHot), typeof(bool), typeof(CaptionButton), new PropertyMetadata(false));

    public static readonly DependencyProperty HotBackgroundProperty =
        DependencyProperty.Register(nameof(HotBackground), typeof(Brush), typeof(CaptionButton), new PropertyMetadata(null));

    public static readonly DependencyProperty HotForegroundProperty =
        DependencyProperty.Register(nameof(HotForeground), typeof(Brush), typeof(CaptionButton), new PropertyMetadata(null));

    public bool IsHot
    {
        get => (bool)GetValue(IsHotProperty);
        set => SetValue(IsHotProperty, value);
    }

    public Brush? HotBackground
    {
        get => (Brush?)GetValue(HotBackgroundProperty);
        set => SetValue(HotBackgroundProperty, value);
    }

    public Brush? HotForeground
    {
        get => (Brush?)GetValue(HotForegroundProperty);
        set => SetValue(HotForegroundProperty, value);
    }

    public bool IsDown
    {
        get => IsPressed;
        set => IsPressed = value;
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        IsHot = true;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        IsHot = false;
    }
}
