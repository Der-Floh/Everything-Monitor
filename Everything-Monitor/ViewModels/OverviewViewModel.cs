using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class OverviewViewModel : PageViewModel
{
    private const int ShownFolders = 7;
    private const string JournalDisabled = "Everything's index journal is turned off";

    private readonly IndexMonitor _monitor;
    private readonly UsageHistory _history;
    private IndexSnapshot? _snapshot;
    private long _memoryInUse;

    public OverviewViewModel(IndexMonitor monitor, UsageHistory history, ReadingViewModel reading, FoldersViewModel folders, ExcludeListViewModel excludeList, MemoryViewModel memory, ActivityViewModel activity) : base("Overview", "\uE80F")
    {
        _monitor = monitor;
        _history = history;
        Reading = reading;
        ReviewCommand = new RelayCommand(() =>
        {
            excludeList.IsSuggestionsShown = true;
            excludeList.IsOpen = true;
        }, () => _snapshot?.Suggestions.Count > 0);
        ShowFoldersCommand = new RelayCommand(() => folders.IsOpen = true);
        ShowMemoryCommand = new RelayCommand(() => memory.IsOpen = true);
        ShowActivityCommand = new RelayCommand(() => activity.IsOpen = true);
        monitor.IndexRead += ShowIndex;
        monitor.LiveValuesRead += ShowLiveValues;
    }

    public ReadingViewModel Reading { get; }

    public ICommand ReviewCommand { get; }

    public ICommand ShowFoldersCommand { get; }

    public ICommand ShowMemoryCommand { get; }

    public ICommand ShowActivityCommand { get; }

    public string MemoryText { get; private set => Set(ref field, value); } = string.Empty;

    public string VersionText { get; private set => Set(ref field, value); } = string.Empty;

    public string StartedText { get; private set => Set(ref field, value); } = string.Empty;

    public string SuggestedMemoryText { get; private set => Set(ref field, value); } = string.Empty;

    public string SuggestedDetails { get; private set => Set(ref field, value); } = string.Empty;

    public string RestMemoryText { get; private set => Set(ref field, value); } = string.Empty;

    public string RestDetails { get; private set => Set(ref field, value); } = string.Empty;

    public string ProgramMemoryText { get; private set => Set(ref field, value); } = string.Empty;

    public double SuggestedShare { get; private set => Set(ref field, value); }

    public double RestShare { get; private set => Set(ref field, value); }

    public double ProgramShare { get; private set => Set(ref field, value); }

    public string ItemsText { get; private set => Set(ref field, value); } = string.Empty;

    public string ItemsDetails { get; private set => Set(ref field, value); } = string.Empty;

    public string DatabaseText { get; private set => Set(ref field, value); } = string.Empty;

    public string DatabaseDetails { get; private set => Set(ref field, value); } = string.Empty;

    public string UpdatesText { get; private set => Set(ref field, value); } = string.Empty;

    public string UpdatesDetails { get; private set => Set(ref field, value); } = string.Empty;

    public string ProcessorText { get; private set => Set(ref field, value); } = string.Empty;

    public string ProcessorDetails { get; private set => Set(ref field, value); } = string.Empty;

    public IReadOnlyList<PathRow> LargestFolders { get; private set => Set(ref field, value); } = [];

    public LiveList<PathRow> BusiestFolders { get; } = [];

    public string NoActivityText { get; private set => Set(ref field, value); } = string.Empty;

    private void ShowIndex(IndexSnapshot snapshot)
    {
        _snapshot = snapshot;
        var largest = snapshot.LargestFolders.Take(ShownFolders).Select(folder => FolderRow.Of(folder, null, snapshot.Counts.Items)).ToList();
        LargestFolders = [.. largest.Select(row => new PathRow(row.ParentPath, row.Folder, row.Node.Path, (double)row.Items / Math.Max(1, largest[0].Items), row.ItemsText))];
        ShowMemory();
    }

    private void ShowLiveValues(LiveValues values)
    {
        _memoryInUse = values.Usage.InUse;
        ShowMemory();
        ShowProgram();
        ShowActivity(values);
        ProcessorText = Texts.Percent(_history.ProcessorShare);
        ProcessorDetails = $"Average {SinceText(_history.Covered)}";
        if (values.Counts is { } counts)
        {
            ItemsText = Texts.Number(counts.Items);
            ItemsDetails = $"{Texts.Count(counts.Files, "file", "files")}, {Texts.Count(counts.Folders, "folder", "folders")}";
        }
    }

    private void ShowProgram()
    {
        if (_monitor.Everything is not { } everything)
            return;

        VersionText = $"Everything {everything.Connection.Version}";
        StartedText = everything.StartedAt is { } started ? $"Running since {Texts.Moment(started)}" : string.Empty;
        var database = everything.Program.DatabasePath is { } path ? new FileInfo(path) : null;
        DatabaseText = database is { Exists: true } ? ByteSize.Format(database.Length) : "–";
        DatabaseDetails = database is { Exists: true } ? $"Saved {Texts.Moment(database.LastWriteTime)}" : "Not found";
    }

    private void ShowActivity(LiveValues values)
    {
        if (values.Activity is not { } activity)
        {
            UpdatesText = "–";
            UpdatesDetails = JournalDisabled;
            NoActivityText = $"{JournalDisabled}, so there's no record of what changes.";
            BusiestFolders.Clear();
            return;
        }

        UpdatesText = $"{Texts.Number((long)Math.Round(activity.UpdatesPerMinute.Average()))} per minute";
        UpdatesDetails = $"Average of the last {ChangeHistory.ShownMinutes} minutes";
        NoActivityText = $"Nothing has changed in the last {ChangeHistory.ShownMinutes} minutes.";
        BusiestFolders.Update([.. ActivityRow.ListOf(activity.BusiestFolders).Select(row => new PathRow(row.ParentPath, row.Folder, row.FullPath, row.BarLength, row.TotalText))]);
    }

    /// <summary>Divides the memory in use. What isn't part of the index belongs to the program itself.</summary>
    private void ShowMemory()
    {
        MemoryText = ByteSize.Format(_memoryInUse);
        if (_snapshot is not { } snapshot || _memoryInUse == 0)
            return;

        var index = Math.Min(snapshot.Cost.TotalBytes, _memoryInUse);
        var suggested = Math.Min(index, snapshot.Suggestions.Sum(suggestion => suggestion.Memory));
        var suggestedItems = snapshot.Suggestions.Sum(suggestion => suggestion.Items);
        SuggestedShare = (double)suggested / _memoryInUse;
        RestShare = (double)(index - suggested) / _memoryInUse;
        ProgramShare = (double)(_memoryInUse - index) / _memoryInUse;
        SuggestedMemoryText = ByteSize.Format(suggested);
        SuggestedDetails = snapshot.Suggestions.Count > 0 ? $"{Texts.Count(snapshot.Suggestions.Count, "suggestion", "suggestions")} with {Texts.Items(suggestedItems)}" : "No suggestions";
        RestMemoryText = ByteSize.Format(index - suggested);
        RestDetails = Texts.Items(snapshot.Counts.Items - suggestedItems);
        ProgramMemoryText = ByteSize.Format(_memoryInUse - index);
    }

    private static string SinceText(TimeSpan time) => time >= TimeSpan.FromMinutes(1) ? $"of the last {Texts.Count((long)Math.Round(time.TotalMinutes), "minute", "minutes")}" : "since you opened this window";
}
