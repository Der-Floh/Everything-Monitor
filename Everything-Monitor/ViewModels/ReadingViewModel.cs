using System.Windows.Input;

using EverythingMonitor.Services;

namespace EverythingMonitor.ViewModels;

/// <summary>When the folders were read, and the button to read them again.</summary>
internal sealed class ReadingViewModel : ObservableObject
{
    public ReadingViewModel(IndexMonitor monitor)
    {
        RefreshCommand = new RelayCommand(async () => await monitor.ReadIndexAsync(), () => !IsReading && monitor.State == Models.MonitorState.Ready);
        monitor.IndexRead += snapshot => UpdatedText = $"Updated {snapshot.ReadAt:t}";
        monitor.StateChanged += () => IsReading = monitor.IsReadingIndex;
    }

    public ICommand RefreshCommand { get; }

    public string UpdatedText { get; private set => Set(ref field, value); } = string.Empty;

    public bool IsReading
    {
        get;
        private set
        {
            if (Set(ref field, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }
}
