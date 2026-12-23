using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using EverythingMonitor.ViewModels;

namespace EverythingMonitor.Views;

public sealed partial class ExcludeListView : UserControl
{
    public ExcludeListView()
    {
        InitializeComponent();
    }

    private void SuggestionsList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e) => Toggle((e.OriginalSource as FrameworkElement)?.DataContext);

    private void SuggestionsList_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Space)
            return;

        Toggle(SuggestionsList.SelectedItem);
        e.Handled = true;
    }

    private static void Toggle(object? row)
    {
        if (row is SuggestionRow suggestion)
            suggestion.IsTicked = !suggestion.IsTicked;
    }
}
