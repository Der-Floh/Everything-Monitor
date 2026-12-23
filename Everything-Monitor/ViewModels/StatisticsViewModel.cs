using System.Windows;
using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class StatisticsViewModel : PageViewModel
{
    private const string DatabaseSection = "Database";
    private const string NotRead = "Only Everything's own Statistics window has these. It opens for a moment while they're read, and Everything goes through its whole index for that.";

    private readonly IndexMonitor _monitor;
    private readonly IDialogs _dialogs;
    private IndexSnapshot? _snapshot;

    public StatisticsViewModel(IndexMonitor monitor, IDialogs dialogs) : base("Statistics", "\uE9D2")
    {
        _monitor = monitor;
        _dialogs = dialogs;
        ReadCommand = new RelayCommand(async () => await ReadAsync(), () => !IsReading && monitor.State == MonitorState.Ready);
        CopyCommand = new RelayCommand(() => Clipboard.SetText(ToText()), () => Database.Count > 0);
        monitor.IndexRead += snapshot =>
        {
            _snapshot = snapshot;
            ShowDatabase();
        };
        monitor.LiveValuesRead += ShowJournal;
    }

    public ICommand ReadCommand { get; }

    public ICommand CopyCommand { get; }

    public IReadOnlyList<ValueRow> Database { get; private set => Set(ref field, value); } = [];

    public LiveList<ValueRow> Journal { get; } = [];

    public IReadOnlyList<TimingRow> Timings { get; private set => Set(ref field, value); } = [];

    public IReadOnlyList<ChangeRow> Changes { get; private set => Set(ref field, value); } = [];

    public EverythingStatistics? Statistics
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(HasStatistics), nameof(StatisticsHint), nameof(ReadText));
        }
    }

    public bool HasStatistics => Statistics is not null;

    public string ReadText => HasStatistics ? "Read again" : "Read now";

    public string StatisticsHint => HasReadingFailed
        ? "Everything's Statistics window couldn't be read. If Everything runs as administrator, this app has to as well."
        : Statistics is { } statistics ? $"From Everything's own Statistics window, read {Texts.Moment(statistics.ReadAt)}." : NotRead;

    public bool HasReadingFailed
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(StatisticsHint));
        }
    }

    public bool IsReading
    {
        get;
        private set
        {
            if (Set(ref field, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    private async Task ReadAsync()
    {
        if (_monitor.Everything is not { } everything)
            return;

        IsReading = true;
        HasReadingFailed = false;
        try
        {
            if (await StatisticsReader.ReadAsync(everything.Program) is { } statistics)
                Show(statistics);
            else
                HasReadingFailed = true;
        }
        catch (EverythingUnavailableException)
        {
            _monitor.Reconnect();
        }
        finally
        {
            IsReading = false;
            _dialogs.BringToFront();
        }
    }

    private void Show(EverythingStatistics statistics)
    {
        Statistics = statistics;
        Timings = [.. new[] { "Build", "Update", "Load", "Save", "Query", "Sort" }.Select(task => new TimingRow(
            task,
            StatisticsValue.OrMissing(statistics.ValueOf(task, "Count")),
            StatisticsValue.Duration(statistics.ValueOf(task, "Last duration")),
            StatisticsValue.Duration(statistics.ValueOf(task, "Average duration")),
            StatisticsValue.Duration(statistics.ValueOf(task, "Maximum duration")),
            StatisticsValue.Duration(statistics.ValueOf(task, "Total duration")),
            StatisticsValue.Moment(statistics.ValueOf(task, $"Last {task.ToLowerInvariant()} date"), Texts.SingleMoment)))];
        Changes = [.. new[] { "Created", "Modified", "Deleted", "Moved" }.Select(kind => new ChangeRow(
            kind,
            StatisticsValue.OrMissing(statistics.ValueOf(DatabaseSection, $"Files {kind.ToLowerInvariant()}")),
            StatisticsValue.OrMissing(statistics.ValueOf(DatabaseSection, $"Folders {kind.ToLowerInvariant()}"))))];
        ShowDatabase();
    }

    /// <summary>Shows the exact sizes from Everything's window if it was read, and calculated ones otherwise.</summary>
    private void ShowDatabase()
    {
        if (_snapshot is not { } snapshot || _monitor.Everything is not { } everything)
            return;

        var cost = snapshot.Cost;
        var isStillValid = Statistics?.ReadAt > snapshot.ReadAt;
        string Exactly(string key, string calculated) => isStillValid && Statistics!.ValueOf(DatabaseSection, key) is { Length: > 0 } exact ? exact : calculated;
        Database =
        [
            new("Location", Exactly("Location", everything.Program.DatabasePath ?? "–")),
            new("Version", $"Everything {everything.Connection.Version}"),
            new("Indexed properties", string.Join(", ", cost.Properties.Where(property => property.DataBytes > 0).Select(property => property.Name))),
            new("Fast sorts", string.Join(", ", cost.Properties.Where(property => property.FastSortBytes > 0).Select(property => property.Name))),
            new("Files", Texts.Number(snapshot.Counts.Files)),
            new("Folders", Texts.Number(snapshot.Counts.Folders)),
            new("Indexes", string.Join(", ", snapshot.Indexes.GroupBy(drive => drive.IndexType).Select(type => $"{type.Count():N0} × {type.Key}"))),
            new("Size of the data", Exactly("Total data size", About(cost.Properties.Sum(property => property.DataBytes)))),
            new("Size of the fast sorts", Exactly("Total index size", About(cost.Properties.Sum(property => property.FastSortBytes)))),
            new("Total size", Exactly("Total size", About(cost.TotalBytes))),
        ];
    }

    private void ShowJournal(LiveValues values)
    {
        if (values.Counts is null)
            return;

        Journal.Update(values.Journal is { } journal
            ?
            [
                new("Enabled", "Yes"),
                new("ID", $"0x{journal.Id:x16}"),
                new("Size", $"{journal.Size:N0} bytes"),
                new("Max size", $"{journal.MaxSize:N0} bytes"),
                new("First item ID", journal.FirstChangeId.ToString()),
                new("Next item ID", journal.NextChangeId.ToString()),
                new("Item count", $"{journal.NextChangeId - journal.FirstChangeId:N0}"),
            ]
            : [new("Enabled", "No")]);
    }

    private string ToText()
    {
        if (Statistics is { } statistics)
            return statistics.Text;

        var lines = Database.Prepend(new("Database", string.Empty)).Append(new(string.Empty, string.Empty)).Append(new("Journal", string.Empty)).Concat(Journal);
        return string.Join(Environment.NewLine, lines.Select(row => row.Value.Length > 0 ? $"{row.Name}:\t{row.Value}" : row.Name));
    }

    private static string About(long bytes) => $"about {ByteSize.Format(bytes)}";
}
