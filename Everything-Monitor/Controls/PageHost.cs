using System.Windows;
using System.Windows.Controls;

namespace EverythingMonitor.Controls;

/// <summary>Shows one page at a time. A page is only created when it's opened first and then keeps its state.</summary>
internal sealed class PageHost : Grid
{
    public static readonly DependencyProperty PageProperty =
        DependencyProperty.Register(nameof(Page), typeof(object), typeof(PageHost), new PropertyMetadata(null, (host, _) => ((PageHost)host).ShowPage()));

    public object? Page
    {
        get => GetValue(PageProperty);
        set => SetValue(PageProperty, value);
    }

    private void ShowPage()
    {
        if (Page is not null && !Children.Cast<ContentPresenter>().Any(view => view.Content == Page))
            Children.Add(new ContentPresenter { Content = Page });

        foreach (ContentPresenter view in Children)
            view.Visibility = view.Content == Page ? Visibility.Visible : Visibility.Collapsed;
    }
}
