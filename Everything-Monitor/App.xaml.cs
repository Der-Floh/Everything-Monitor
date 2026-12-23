using System.Windows;

using EverythingMonitor.Services;
using EverythingMonitor.Theming;
using EverythingMonitor.ViewModels;
using EverythingMonitor.Views;

namespace EverythingMonitor;

public sealed partial class App : Application
{
    private bool _isShowingError;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShowUnexpectedErrors();
        ControlDefaults.Register();
        Theme.Follow(this);

        var store = new SettingsStore(EverythingMonitor.Properties.Settings.Default);
        var settings = store.Load();
        InterfaceScale.Apply(this, settings.ScalePercent);
        MainWindow = new MainWindow(dialogs => new MainViewModel(store, settings, AboutInfoFactory.Create(), dialogs));
        MainWindow.Show();
    }

    private void ShowUnexpectedErrors()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ShowUnexpectedError(e.ExceptionObject as Exception);
        DispatcherUnhandledException += (_, e) =>
        {
            var canKeepRunning = MainWindow is { IsLoaded: true };
            if (!canKeepRunning)
                return;

            e.Handled = true;
            if (_isShowingError)
                return;

            _isShowingError = true;
            ShowUnexpectedError(e.Exception);
            _isShowingError = false;
        };
    }

    private static void ShowUnexpectedError(Exception? exception) =>
        MessageBox.Show($"An unexpected error occurred: {exception?.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
