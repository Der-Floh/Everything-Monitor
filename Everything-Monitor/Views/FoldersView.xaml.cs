using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using EverythingMonitor.ViewModels;

namespace EverythingMonitor.Views;

public sealed partial class FoldersView : UserControl
{
    private const double SmallestWidthWithDetails = 1030;
    private const double DetailsWidth = 312;

    public FoldersView()
    {
        InitializeComponent();
        SizeChanged += (_, e) => DetailsPanel.Width = e.NewSize.Width >= SmallestWidthWithDetails ? DetailsWidth : 0;
    }

    private FoldersViewModel ViewModel => (FoldersViewModel)DataContext;

    private static FolderRow RowOf(object element) => (FolderRow)((FrameworkElement)element).DataContext;

    /// <summary>The whole cell belongs to the tick box, so a click next to it doesn't open the folder.</summary>
    private void TickCell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var row = RowOf(sender);
        row.IsTicked = !row.IsTicked;
        e.Handled = true;
    }

    private void TreeRow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var isDoubleClick = e.ClickCount > 1;
        if (!isDoubleClick)
            ViewModel.Toggle(RowOf(sender));
    }

    private void FoldersList_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (ViewModel.Selected is not { } row)
            return;

        switch (e.Key)
        {
            case Key.Space:
                row.IsTicked = !row.IsTicked;
                break;
            case Key.Right when ViewModel.IsTreeShown && row is { HasChildren: true, IsExpanded: false }:
            case Key.Left when ViewModel.IsTreeShown && row.IsExpanded:
                ViewModel.Toggle(row);
                break;
            case Key.Left when ViewModel.IsTreeShown && row.Parent is not null:
                ViewModel.Selected = row.Parent;
                break;
            default:
                return;
        }

        // The rows were moved, so the list would leave the focus on another one.
        if (FoldersList.ItemContainerGenerator.ContainerFromItem(ViewModel.Selected) is ListBoxItem item)
            item.Focus();
        e.Handled = true;
    }
}
