using System.Windows.Input;

using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>Changes Everything's exclude list, shows how that's going and can take the last change back.</summary>
internal sealed class ExcludeWorkViewModel : ObservableObject
{
    private readonly IndexMonitor _monitor;
    private readonly SettingsViewModel _settings;
    private readonly IDialogs _dialogs;
    private IReadOnlyList<string> _added = [];
    private IReadOnlyList<string> _removed = [];

    public ExcludeWorkViewModel(IndexMonitor monitor, SettingsViewModel settings, IDialogs dialogs)
    {
        _monitor = monitor;
        _settings = settings;
        _dialogs = dialogs;
        UndoCommand = new RelayCommand(async () => await ReplaceAsync(entries => entries.Except(_added).Concat(_removed)));
        DismissCommand = new RelayCommand(Dismiss);
        RestartAsAdministratorCommand = new RelayCommand(() => Administrator.Restart());
        monitor.Connected += ForgetResult;
    }

    /// <summary>Raised after the exclude list has changed and the index was read again.</summary>
    public event Action? Finished;

    public ICommand UndoCommand { get; }

    public ICommand DismissCommand { get; }

    public ICommand RestartAsAdministratorCommand { get; }

    public ExcludePhase Phase
    {
        get;
        private set
        {
            if (Set(ref field, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public string ResultText { get; private set => Set(ref field, value); } = string.Empty;

    public string ResultDetails { get; private set => Set(ref field, value); } = string.Empty;

    public bool CanUndo { get; private set => Set(ref field, value); }

    public bool CanRestartAsAdministrator => !Administrator.IsCurrentUser;

    public async Task ExcludeAsync(IReadOnlyList<ExcludeChoice> choices)
    {
        if (FindChangeableList() is not { } list || (_settings.AsksBeforeExcluding && !_dialogs.ConfirmExclude(choices)))
            return;

        var (memory, items) = (choices.Sum(choice => choice.Memory), choices.Sum(choice => choice.Items));
        await ChangeAsync(
            list,
            () => list.AddAsync([.. choices.SelectMany(choice => choice.Entries)], [.. choices.Select(choice => choice.Folder).OfType<string>()]),
            items > 0 ? $"Done. The index is about {ByteSize.Format(memory)} smaller." : "Done. Everything won't add this folder to its index.",
            items > 0 ? $"{Texts.Items(items)} {(items == 1 ? "is" : "are")} no longer searched" : "It wasn't in there before");
    }

    public Task RemoveAsync(string entry) => ReplaceAsync(entries => entries.Where(other => other != entry));

    private async Task ReplaceAsync(Func<IReadOnlyList<string>, IEnumerable<string>> change)
    {
        if (FindChangeableList() is not { } list)
            return;

        var current = list.Read().Entries;
        string[] changed = [.. change(current)];
        await ChangeAsync(
            list,
            () => list.ReplaceAsync(changed),
            changed.Length < current.Count ? "Done. Everything searches there again." : "Done. Everything doesn't search there anymore.",
            "The index was updated");
    }

    /// <summary>While the list is turned off, Everything wouldn't show in any way that it has taken a change.</summary>
    private ExcludeList? FindChangeableList()
    {
        if (Phase == ExcludePhase.Busy || _monitor.Everything is not { } everything)
            return null;
        if (everything.ExcludeList.Read().IsEnabled)
            return everything.ExcludeList;

        if (_dialogs.ConfirmOpenOptions())
            everything.Program.Open(EverythingPage.ExcludeList);
        return null;
    }

    private async Task ChangeAsync(ExcludeList list, Func<Task<bool>> change, string resultText, string resultDetails)
    {
        Phase = ExcludePhase.Busy;
        try
        {
            var before = list.Read();
            var isDone = await change();
            var after = list.Read();
            await _monitor.ReadIndexAsync();

            _added = [.. after.Entries.Except(before.Entries)];
            _removed = [.. before.Entries.Except(after.Entries)];
            CanUndo = after.IsKnown;
            ResultText = resultText;
            ResultDetails = resultDetails;
            Phase = isDone ? ExcludePhase.Done : ExcludePhase.Failed;
        }
        catch (EverythingUnavailableException)
        {
            Phase = ExcludePhase.Failed;
            _monitor.Reconnect();
        }

        Finished?.Invoke();
    }

    private void Dismiss()
    {
        if (Phase != ExcludePhase.Busy)
            Phase = ExcludePhase.Idle;
    }

    /// <summary>The next Everything can be another one, whose list has nothing to do with the last change.</summary>
    private void ForgetResult()
    {
        if (Phase == ExcludePhase.Done)
            Phase = ExcludePhase.Idle;
    }
}
