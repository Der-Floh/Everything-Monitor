using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EverythingMonitor.Views;

public sealed partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
    }

    /// <summary>A closed list would take its next value instead of letting the page scroll.</summary>
    private void SettingList_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var list = (ComboBox)sender;
        if (list.IsDropDownOpen)
            return;

        e.Handled = true;
        ((UIElement)list.Parent).RaiseEvent(new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta) { RoutedEvent = MouseWheelEvent });
    }

    /// <summary>In another size, the page is longer or shorter, which can move the setting out of view.</summary>
    private void ScaleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
            ScaleCard.BringIntoView();
    }
}
