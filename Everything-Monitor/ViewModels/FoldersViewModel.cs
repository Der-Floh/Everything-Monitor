using System.Collections.ObjectModel;
using System.Windows.Input;

using EverythingMonitor.Controls;
using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class FoldersViewModel : ExcludingPageViewModel
{
    private const long SmallestRest = 50;
    private const string SmallerFolders = "Smaller folders";
    private static readonly char[] PastedAroundPath = [' ', '"', '\\', '/'];

    private readonly IndexMonitor _monitor;
    private readonly IDialogs _dialogs;
    private IReadOnlyList<FolderRow> _drives = [];
    private IReadOnlyList<FolderRow> _largest = [];
    private Dictionary<FolderRow, IReadOnlyList<FolderRow>> _subfolders = [];
    private IndexSnapshot? _snapshot;

    public FoldersViewModel(IndexMonitor monitor, ExcludeWorkViewModel work, ReadingViewModel reading, IDialogs dialogs) : base("Folders", "\uE8B7", monitor, work)
    {
        _monitor = monitor;
        _dialogs = dialogs;
        Reading = reading;
        SearchCommand = new RelayCommand(() => monitor.Everything?.Program.SearchIn(FolderPath.ToWindowsPath(Selected!.Node.Path)), () => Selected is not null);
        ShowInExplorerCommand = new RelayCommand(async () => await ShowInExplorerAsync(FolderPath.ToWindowsPath(Selected!.Node.Path)), () => Selected is not null);
        TickCommand = new RelayCommand(() => Selected!.IsTicked = !Selected.IsTicked, () => Selected is { CanTick: true });
    }

    public ReadingViewModel Reading { get; }

    public ICommand SearchCommand { get; }

    public ICommand ShowInExplorerCommand { get; }

    public ICommand TickCommand { get; }

    public string Description { get; private set => Set(ref field, value); } = "Where the items of your index are. Tick a folder to take it out of the index.";

    public ObservableCollection<FolderRow> Rows { get; } = [];

    public IReadOnlyList<TreemapTile> Tiles { get; private set => Set(ref field, value); } = [];

    public FolderView View
    {
        get;
        set
        {
            if (!Set(ref field, value))
                return;

            if (value == FolderView.Tree && Selected is not null)
                Reveal(Selected);
            ShowRows();
        }
    }

    public FolderOrder Order
    {
        get;
        set
        {
            if (Set(ref field, value))
                ShowRows();
        }
    }

    /// <summary>A part of a path, or a whole path. Only a whole path also finds a folder that's too small for the lists.</summary>
    public string Filter
    {
        get;
        set
        {
            if (!Set(ref field, value))
                return;

            ShowRows();
            if (Rows.Count == 0 && FolderPath.ParentOf(SearchedText) is not null)
                _ = FindSmallFolderAsync(SearchedText);
        }
    } = string.Empty;

    public bool IsFiltered => SearchedText.Length > 0;

    public bool IsMapShown => View == FolderView.Map && !IsFiltered;

    /// <summary>Whether the rows are indented and can be opened.</summary>
    public bool IsTreeShown => View == FolderView.Tree && !IsFiltered;

    public string EmptyText { get; private set => Set(ref field, value); } = string.Empty;

    public FolderRow? Selected
    {
        get;
        set
        {
            if (value is { IsRest: true } || !Set(ref field, value))
                return;

            Raise(nameof(HasSelected), nameof(Hint));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool HasSelected => Selected is not null;

    /// <summary>Why the selected folder is suggested, or nothing if it isn't.</summary>
    public string? Hint => Selected is { Node.Suggestion.Rule: { } rule } row && _snapshot is { } snapshot
        ? $"{rule.Reason} Without this folder, the index is {Texts.Percent((double)row.Memory / snapshot.Cost.TotalBytes)} smaller."
        : null;

    private string SearchedText => Filter.Trim(PastedAroundPath);

    public void Toggle(FolderRow row)
    {
        if (!row.HasChildren || !IsTreeShown)
            return;

        row.IsExpanded = !row.IsExpanded;
        var next = Rows.IndexOf(row) + 1;
        if (row.IsExpanded)
        {
            foreach (var subfolder in ExpandedBelow(row).ToList())
                Rows.Insert(next++, subfolder);
        }
        else
        {
            if (Selected is not null && IsBelow(Selected, row))
                Selected = row;
            while (next < Rows.Count && IsBelow(Rows[next], row))
                Rows.RemoveAt(next);
        }
    }

    protected override void Show(IndexSnapshot snapshot)
    {
        var expanded = new HashSet<string>(AllRows().Where(row => row.IsExpanded).Select(row => row.Node.Path), StringComparer.OrdinalIgnoreCase);
        var ticked = new HashSet<string>(AllRows().Where(row => row is { IsTicked: true, IsCovered: false }).Select(row => row.Node.Path), StringComparer.OrdinalIgnoreCase);
        var selected = Selected?.Node.Path;
        var isFirst = !snapshot.Drives.Any(drive => _drives.Any(known => known.Node.Path == drive.Path));

        _snapshot = snapshot;
        _subfolders = [];
        _drives = [.. snapshot.Drives.Select(drive => AddRow(drive, null))];
        var rowOf = AllRows().ToDictionary(row => row.Node);
        _largest = [.. snapshot.LargestFolders.Select(node => rowOf[node])];
        foreach (var row in rowOf.Values)
        {
            row.IsExpanded = isFirst ? row.IsRoot : expanded.Contains(row.Node.Path);
            row.IsTicked = ticked.Contains(row.Node.Path);
        }

        Description = $"Where your {Texts.Items(snapshot.Counts.Items)} are. Tick a folder to take it out of the index.";
        var newlySelected = rowOf.Values.FirstOrDefault(row => row.Node.Path == selected) ?? _largest.FirstOrDefault();
        if (isFirst && newlySelected is not null)
            Reveal(newlySelected);
        ShowRows(newlySelected);
    }

    protected override IReadOnlyList<ExcludeChoice> FindChoices() =>
        [.. AllRows().Where(row => row is { IsTicked: true, IsCovered: false }).Select(row => new ExcludeChoice(row.Folder, [row.Node.Path], row.Node.Path, row.Items + 1, row.Memory))];

    protected override string Describe(int count) => Texts.Count(count, "folder", "folders");

    private FolderRow AddRow(FolderNode node, FolderRow? parent)
    {
        var row = FolderRow.Of(node, parent, _snapshot!.Counts.Items);
        row.Ticked += () => UpdateTicks(row);
        _subfolders[row] = [.. node.Children.Select(child => AddRow(child, row))];
        return row;
    }

    private static void Reveal(FolderRow row)
    {
        for (var parent = row.Parent; parent is not null; parent = parent.Parent)
            parent.IsExpanded = true;
    }

    private async Task FindSmallFolderAsync(string path)
    {
        if (_snapshot is not { } snapshot)
            return;

        var folder = await _monitor.FindFolderAsync(path);
        var isStillWanted = SearchedText == path && _snapshot == snapshot && Rows.Count == 0;
        if (folder is null || !isStillWanted)
            return;

        var parent = FolderPath.SelfAndParentsOf(path).Select(above => AllRows().FirstOrDefault(row => string.Equals(row.Node.Path, above, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(row => row is not null);
        var small = AddRow(new FolderNode(FolderPath.NameOf(folder.Path), folder, snapshot.Cost.OfFolder(folder.Path, folder.Items), parent?.Node), parent);
        Rows.Add(small);
        Selected = small;
        EmptyText = string.Empty;
    }

    private async Task ShowInExplorerAsync(string path)
    {
        if (await Task.Run(() => Directory.Exists(path)))
            IOHelper.OpenFolder(path);
        else
            _dialogs.ShowMissingFolder(path);
    }

    private IEnumerable<FolderRow> AllRows() => _subfolders.Keys;

    private void ShowRows() => ShowRows(Selected);

    private void ShowRows(FolderRow? selected)
    {
        Raise(nameof(IsFiltered), nameof(IsMapShown), nameof(IsTreeShown));
        if (_snapshot is null)
            return;

        Rows.Clear();
        foreach (var row in FindShownRows())
            Rows.Add(row);

        EmptyText = Rows.Count == 0 ? $"No folder with this name or path has {Texts.Number(_monitor.SmallestFolder)} items or more." : string.Empty;
        Selected = selected is not null && Rows.Contains(selected) ? selected : Rows.FirstOrDefault(row => !row.IsRest);
        ShowTiles();
    }

    private IEnumerable<FolderRow> FindShownRows()
    {
        if (IsFiltered)
            return Sort(AllRows().Where(row => row.Node.Path.IndexOf(SearchedText, StringComparison.OrdinalIgnoreCase) >= 0));

        return View == FolderView.Tree ? Sort(_drives).SelectMany(drive => ExpandedBelow(drive).Prepend(drive)) : Sort(_largest);
    }

    /// <summary>The rows below a folder that are visible because every folder above them is open.</summary>
    private IEnumerable<FolderRow> ExpandedBelow(FolderRow row)
    {
        if (!row.IsExpanded)
            yield break;

        var subfolders = _subfolders[row];
        foreach (var subfolder in Sort(subfolders))
        {
            yield return subfolder;
            foreach (var below in ExpandedBelow(subfolder))
                yield return below;
        }

        if (subfolders.Count > 0 && FolderRow.RestOf(row, subfolders, _snapshot!.Counts.Items) is { Items: >= SmallestRest } rest)
            yield return rest;
    }

    private IEnumerable<FolderRow> Sort(IEnumerable<FolderRow> rows) => Order switch
    {
        FolderOrder.Items => rows.OrderByDescending(row => row.Items),
        FolderOrder.Memory => rows.OrderByDescending(row => row.Memory),
        FolderOrder.Size => rows.OrderByDescending(row => row.Size),
        FolderOrder.Name => rows.OrderBy(row => IsTreeShown ? row.Name : row.Node.Path, StringComparer.CurrentCultureIgnoreCase),
        _ => throw new NotSupportedException($"Unsupported order: {Order}"),
    };

    private void ShowTiles()
    {
        if (!IsMapShown)
            return;

        var shown = _largest.Select(row => new TreemapTile(row.Folder, row.ItemsText, $"{row.Node.Path}{Environment.NewLine}{Texts.Items(row.Items)}, {row.MemoryText}", row.Items, row.IsSuggested, row.IsTicked, row));
        var smaller = _snapshot!.Counts.Items - _largest.Sum(row => row.Items);
        Tiles = smaller > 0 ? [.. shown, new TreemapTile(SmallerFolders, Texts.Number(smaller), $"{Texts.Items(smaller)} in smaller folders", smaller, false, false, null)] : [.. shown];
    }

    private void UpdateTicks(FolderRow ticked)
    {
        foreach (var row in AllRows().Concat(Rows).Where(row => IsBelow(row, ticked)))
            row.UpdateTick();
        ShowTiles();
        Work.DismissCommand.Execute(null);
        UpdateChoices();
    }

    private static bool IsBelow(FolderRow row, FolderRow other)
    {
        for (var parent = row.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent == other)
                return true;
        }

        return false;
    }
}
