using System.Windows;
using System.Windows.Media;

using EverythingMonitor.Controls;
using EverythingMonitor.Models;
using EverythingMonitor.Theming;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Views;

public sealed partial class AboutWindow : FluentWindow
{
    internal AboutWindow(AboutInfo aboutInfo)
    {
        InitializeComponent();
        DataContext = aboutInfo;
        AppImage.Source = AppIcon.Load((int)Math.Round(AppImage.Width * VisualTreeHelper.GetDpi(this).DpiScaleX * InterfaceScale.Factor));
    }

    private void ProjectLink_Click(object sender, RoutedEventArgs e) => IOHelper.OpenUrl(AboutInfo.ProjectUrl);
}
