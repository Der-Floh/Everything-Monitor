using System.Windows;

using EverythingMonitor.Controls;
using EverythingMonitor.ViewModels;

namespace EverythingMonitor.Views;

public sealed partial class ExcludeDialog : FluentWindow
{
    internal ExcludeDialog(ExcludeQuestion question)
    {
        InitializeComponent();
        DataContext = question;
    }

    private void ExcludeButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
