using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class ActivityViewModel : PageViewModel
{
    public ActivityViewModel(IndexMonitor monitor) : base("Activity", "\uE9D9")
    {
        PauseCommand = new RelayCommand(() => IsPaused = !IsPaused);
        OpenOptionsCommand = new RelayCommand(() => monitor.Everything?.Program.Open(EverythingPage.Indexes));
        monitor.LiveValuesRead += Show;
    }

    public ICommand PauseCommand { get; }

    public ICommand OpenOptionsCommand { get; }

    public bool IsPaused { get; private set => Set(ref field, value); }

    /// <summary>Whether there's nothing to show because Everything keeps no journal.</summary>
    public bool IsJournalDisabled { get; private set => Set(ref field, value); }

    public IReadOnlyList<int> Updates { get; private set => Set(ref field, value); } = [];

    public DateTime LastMinute { get; private set => Set(ref field, value); }

    public string StoredText { get; private set => Set(ref field, value); } = string.Empty;

    public string ReachesBackText { get; private set => Set(ref field, value); } = string.Empty;

    public string SizeText { get; private set => Set(ref field, value); } = string.Empty;

    public LiveList<ActivityRow> Rows { get; } = [];

    public bool HasNoChanges { get; private set => Set(ref field, value); }

    private void Show(LiveValues values)
    {
        if (IsPaused || values.Counts is null)
            return;

        IsJournalDisabled = values.Journal is null;
        if (values is not { Journal: { } journal, Activity: { } activity })
            return;

        Updates = activity.UpdatesPerMinute;
        LastMinute = activity.LastMinute;
        StoredText = Texts.Number((long)(journal.NextChangeId - journal.FirstChangeId));
        ReachesBackText = activity.ReachesBackTo is { } oldest ? Texts.SingleMoment(oldest) : "–";
        SizeText = $"{ByteSize.Format((long)journal.Size)} of {ByteSize.Format((long)journal.MaxSize)}";
        Rows.Update(ActivityRow.ListOf(activity.BusiestFolders));
        HasNoChanges = Rows.Count == 0;
    }
}
