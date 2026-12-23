using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class ExcludeListViewModel : ExcludingPageViewModel
{
    private readonly IndexMonitor _monitor;
    private readonly IDialogs _dialogs;
    private IndexCost? _cost;

    public ExcludeListViewModel(IndexMonitor monitor, ExcludeWorkViewModel work, IDialogs dialogs) : base("Exclude list", "\uECE4", monitor, work)
    {
        _monitor = monitor;
        _dialogs = dialogs;
        TickAllCommand = new RelayCommand(TickAll, () => Suggestions.Count > 0);
        AddFolderCommand = new RelayCommand(async () => await AddFolderAsync(), () => work.Phase != ExcludePhase.Busy);
        OpenOptionsCommand = new RelayCommand(() => monitor.Everything?.Program.Open(EverythingPage.ExcludeList));
        Opened += _ => ShowExcluded();
        work.Finished += ShowExcluded;
    }

    public ICommand TickAllCommand { get; }

    public ICommand AddFolderCommand { get; }

    public ICommand OpenOptionsCommand { get; }

    public IReadOnlyList<SuggestionRow> Suggestions
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(SuggestionsTitle), nameof(HasNoSuggestions));
        }
    } = [];

    public IReadOnlyList<ExcludedRow> Excluded
    {
        get;
        private set
        {
            Set(ref field, value);
            Raise(nameof(ExcludedTitle), nameof(HasNoExcluded));
        }
    } = [];

    public string SuggestionsTitle => $"Suggestions ({Suggestions.Count:N0})";

    public string ExcludedTitle => $"Excluded now ({Excluded.Count:N0})";

    public bool HasNoSuggestions => Suggestions.Count == 0;

    public bool HasNoExcluded => Excluded.Count == 0;

    public string NoExcludedTitle { get; private set => Set(ref field, value); } = string.Empty;

    public string NoExcludedText { get; private set => Set(ref field, value); } = string.Empty;

    public bool IsExcludedShown
    {
        get;
        set
        {
            if (Set(ref field, value))
                Raise(nameof(IsSuggestionsShown));
        }
    }

    public bool IsSuggestionsShown
    {
        get => !IsExcludedShown;
        set => IsExcludedShown = !value;
    }

    public string TickAllText { get; private set => Set(ref field, value); } = "Select all";

    /// <summary>Whether Everything ignores the whole list because it's turned off in its options.</summary>
    public bool IsListDisabled { get; private set => Set(ref field, value); }

    /// <summary>Reads the list again, because it can also be changed in Everything's options.</summary>
    public void ShowExcluded()
    {
        if (_monitor.Everything is not { } everything)
            return;

        var list = everything.ExcludeList.Read();
        IsListDisabled = !list.IsEnabled;
        NoExcludedTitle = list.IsKnown ? "Nothing is excluded" : "This list can't be shown";
        NoExcludedText = list.IsKnown
            ? "Everything searches all folders of the drives it has indexed."
            : "The app can't read Everything's settings file. You can still exclude folders here, and see the list in Everything's options.";
        if (list.Entries.SequenceEqual(Excluded.Select(row => row.Entry)))
            return;

        Excluded = [.. list.Entries.Select(entry => new ExcludedRow(entry, new RelayCommand(async () => await Work.RemoveAsync(entry), () => Work.Phase != ExcludePhase.Busy)))];
        _ = FindRulesAsync([.. Excluded.Where(row => row.Kind is not SuggestionRule)]);
    }

    protected override void Show(IndexSnapshot snapshot)
    {
        var ticked = new HashSet<string>(Suggestions.Where(row => row.IsTicked).Select(row => row.Title));
        List<SuggestionRow> rows = [.. snapshot.Suggestions.Select(suggestion => new SuggestionRow(suggestion) { IsTicked = ticked.Contains(suggestion.Rule.Title) })];
        foreach (var row in rows)
        {
            row.Ticked += () =>
            {
                Work.DismissCommand.Execute(null);
                UpdateChoices();
            };
        }

        _cost = snapshot.Cost;
        Suggestions = rows;
        ShowExcluded();
    }

    protected override IReadOnlyList<ExcludeChoice> FindChoices()
    {
        TickAllText = Suggestions.Count > 0 && Suggestions.All(row => row.IsTicked) ? "Select none" : "Select all";
        return [.. Suggestions.Where(row => row.IsTicked).Select(row => new ExcludeChoice(row.Title, row.Suggestion.Entries, row.Suggestion.Paths[0], row.Suggestion.Items, row.Suggestion.Memory))];
    }

    protected override string Describe(int count) => Texts.Count(count, "suggestion", "suggestions");

    private void TickAll()
    {
        var isTicked = !Suggestions.All(row => row.IsTicked);
        foreach (var row in Suggestions)
            row.IsTicked = isTicked;
    }

    private async Task FindRulesAsync(IReadOnlyList<ExcludedRow> rows)
    {
        var rules = await _monitor.TryAskAsync(session => ExcludedKinds.FindByNeighbor(session, [.. rows.Select(row => row.Entry)]));
        foreach (var row in rows)
        {
            if (rules is not null && rules.TryGetValue(row.Entry, out var rule))
                row.Kind = rule;
        }
    }

    private async Task AddFolderAsync()
    {
        if (_dialogs.SelectFolderToExclude()?.TrimEnd('\\') is not { } path)
            return;

        var folder = await _monitor.FindFolderAsync(path);
        var items = folder is null ? 0 : folder.Items + 1;
        await Work.ExcludeAsync([new ExcludeChoice(FolderPath.NameOf(path), [path], folder?.Path, items, _cost?.OfFolder(path, items) ?? 0)]);
    }
}
