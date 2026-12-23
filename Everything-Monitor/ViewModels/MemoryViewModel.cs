using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class MemoryViewModel : PageViewModel
{
    private const double MostlyInRam = 0.8;

    private readonly UsageHistory _history;
    private IndexSnapshot? _snapshot;
    private long _memoryInUse;

    public MemoryViewModel(IndexMonitor monitor, UsageHistory history) : base("Memory", "\uE950")
    {
        _history = history;
        OpenOptionsCommand = new RelayCommand(() => monitor.Everything?.Program.Open(EverythingPage.Indexes));
        monitor.Connected += () => _snapshot = null;
        monitor.IndexRead += ShowIndex;
        monitor.LiveValuesRead += ShowLiveValues;
    }

    public ICommand OpenOptionsCommand { get; }

    public string InUseText { get; private set => Set(ref field, value); } = string.Empty;

    public string InRamText { get; private set => Set(ref field, value); } = string.Empty;

    public string InRamDetails { get; private set => Set(ref field, value); } = string.Empty;

    public IReadOnlyList<ProcessUsage> Samples { get; private set => Set(ref field, value); } = [];

    public string IndexTitle { get; private set => Set(ref field, value); } = "The index";

    public string IndexDetails { get; private set => Set(ref field, value); } = string.Empty;

    public LiveList<PropertyRow> Properties { get; } = [];

    public PropertyRow? Total { get; private set => Set(ref field, value); }

    public string Hint { get; private set => Set(ref field, value); } = string.Empty;

    private void ShowLiveValues(LiveValues values)
    {
        var share = values.Usage.InUse > 0 ? (double)values.Usage.InRam / values.Usage.InUse : 0;
        InUseText = ByteSize.Format(values.Usage.InUse);
        InRamText = ByteSize.Format(values.Usage.InRam);
        InRamDetails = share >= MostlyInRam ? $"{share:P0}, so searches start instantly" : $"{share:P0}. Windows has to load the rest before a search.";
        Samples = _history.Samples;
        _memoryInUse = values.Usage.InUse;
        ShowProperties();
    }

    private void ShowIndex(IndexSnapshot snapshot)
    {
        _snapshot = snapshot;
        IndexTitle = $"The index: {ByteSize.Format(snapshot.Cost.TotalBytes)}";
        IndexDetails = $"{Texts.Items(snapshot.Counts.Items)} × what Everything stores for each of them";
        Hint = HintFor([.. snapshot.Cost.Properties.Where(property => property.IsOptional).Select(NameOf)]);
        ShowProperties();
    }

    private void ShowProperties()
    {
        if (_snapshot is not { } snapshot || _memoryInUse == 0)
            return;

        var properties = snapshot.Cost.Properties;
        var most = Math.Max(1, properties.Max(property => property.TotalBytes));
        Properties.Update([.. properties.Select(property => ToRow(NameOf(property), property.DataBytes, property.FastSortBytes, most, property.IsOptional ? "Yes" : "No"))]);
        Total = ToRow("Together", properties.Sum(property => property.DataBytes), properties.Sum(property => property.FastSortBytes), most, string.Empty);
    }

    private PropertyRow ToRow(string name, long dataBytes, long fastSortBytes, long mostBytes, string optionalText)
    {
        var bytes = dataBytes + fastSortBytes;
        return new PropertyRow(
            name,
            (double)dataBytes / mostBytes,
            (double)fastSortBytes / mostBytes,
            ByteSize.Format(dataBytes),
            fastSortBytes > 0 ? ByteSize.Format(fastSortBytes) : "–",
            Texts.Percent(Math.Min(1, (double)bytes / _memoryInUse)),
            $"{ByteSize.Format(bytes)} of {ByteSize.Format(_memoryInUse)}",
            optionalText);
    }

    private static string HintFor(IReadOnlyList<string> optional) => optional.Count switch
    {
        0 => "Everything only stores what it can't do without.",
        1 => $"You can turn off {optional[0]} in Everything's options. Results still show it then, but searching and sorting by it gets slow.",
        _ => $"You can turn off {string.Join(", ", optional.Take(optional.Count - 1))} and {optional[optional.Count - 1]} in Everything's options. Results still show them then, but searching and sorting by them gets slow.",
    };

    /// <summary>Turns "Date Modified" into "Date modified", but leaves names like "SHA-256" as they are.</summary>
    private static string NameOf(PropertyUsage property)
    {
        var words = property.Name.Split(' ');
        return string.Join(" ", words.Select((word, index) => index > 0 && word.Skip(1).All(char.IsLower) ? word.ToLowerInvariant() : word));
    }
}
