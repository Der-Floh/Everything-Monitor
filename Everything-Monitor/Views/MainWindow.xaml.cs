using System.Windows;

using EverythingMonitor.Controls;
using EverythingMonitor.Theming;
using EverythingMonitor.ViewModels;

namespace EverythingMonitor.Views;

public sealed partial class MainWindow : FluentWindow
{
    private const double UsualWidth = 1280;
    private const double UsualHeight = 800;
    private const double SmallestWidthWithPane = 1072;

    internal MainWindow(Func<IDialogs, MainViewModel> createViewModel)
    {
        InitializeComponent();
        var scale = Math.Max(1, InterfaceScale.Factor);
        Width = Math.Min(UsualWidth * scale, SystemParameters.WorkArea.Width);
        Height = Math.Min(UsualHeight * scale, SystemParameters.WorkArea.Height);

        var viewModel = createViewModel(new Dialogs(this));
        DataContext = viewModel;
        PageLayout.SizeChanged += (_, e) => viewModel.IsNarrow = e.NewSize.Width < SmallestWidthWithPane;
        Loaded += async (_, _) => await viewModel.RunAsync();
        viewModel.Settings.Changed += () => InterfaceScale.Apply(Application.Current, viewModel.Settings.ScalePercent);
        Activated += (_, _) => viewModel.Update();
        StateChanged += (_, _) => viewModel.IsMinimized = WindowState == WindowState.Minimized;
    }
}
