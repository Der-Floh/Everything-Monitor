using System.Windows.Input;

using EverythingMonitor.Services;

namespace EverythingMonitor.ViewModels;

internal sealed class IndexesViewModel : PageViewModel
{
    public IndexesViewModel(IndexMonitor monitor) : base("Indexes", "\uEDA2")
    {
        OpenOptionsCommand = new RelayCommand(() => monitor.Everything?.Program.Open(EverythingPage.Indexes));
        monitor.IndexRead += snapshot => Cards = [.. snapshot.Indexes.Select(drive => new DriveCard(drive, snapshot.Counts.Items))];
    }

    public ICommand OpenOptionsCommand { get; }

    public IReadOnlyList<DriveCard> Cards { get; private set => Set(ref field, value); } = [];
}
