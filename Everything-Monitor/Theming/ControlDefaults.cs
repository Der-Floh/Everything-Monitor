using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;

namespace EverythingMonitor.Theming;

internal static class ControlDefaults
{
    private const int ToolTipMilliseconds = 30_000;

    private static readonly Type[] ClickableTypes =
    [
        typeof(Button),
        typeof(ToggleButton),
        typeof(ComboBox),
        typeof(ListBoxItem),
        typeof(TreeViewItem),
        typeof(MenuItem),
        typeof(Slider),
        typeof(Hyperlink),
    ];

    /// <summary>Has to run before the first window is created.</summary>
    public static void Register()
    {
        foreach (var type in ClickableTypes)
            FrameworkElement.CursorProperty.OverrideMetadata(type, new FrameworkPropertyMetadata(Cursors.Hand));

        ToolTipService.ShowDurationProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(ToolTipMilliseconds));
        // A click on an empty spot of a list focuses its scroll area, which would then show WPF's dotted frame.
        FrameworkElement.FocusVisualStyleProperty.OverrideMetadata(typeof(ScrollViewer), new FrameworkPropertyMetadata(defaultValue: null));
        EventManager.RegisterClassHandler(typeof(Slider), UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(FocusSlider));
    }

    /// <summary>On its own, a slider doesn't take the focus when its track is clicked, and then the arrow keys don't change it.</summary>
    private static void FocusSlider(object sender, MouseButtonEventArgs e) => ((Slider)sender).Focus();
}
