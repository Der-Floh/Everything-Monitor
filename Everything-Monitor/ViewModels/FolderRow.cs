using System.Windows;

using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>A line of the folder lists. The tree also has lines for what's left of a folder besides its larger subfolders.</summary>
internal sealed class FolderRow : ObservableObject
{
    private const double IndentPerLevel = 20;
    private const string RestName = "Smaller folders and files";

    private FolderRow(FolderNode node, FolderRow? parent, string name, IndexCounts counts, long memory, long size, long itemsInIndex)
    {
        Node = node;
        Parent = parent;
        Name = name;
        Items = counts.Items;
        Memory = memory;
        Size = size;
        Share = itemsInIndex > 0 ? (double)counts.Items / itemsInIndex : 0;
        FilesText = Texts.Number(counts.Files);
        FoldersText = Texts.Number(counts.Folders);
    }

    /// <summary>Raised for the ticked row itself, but not for the ones below that it covers.</summary>
    public event Action? Ticked;

    public FolderNode Node { get; }

    public FolderRow? Parent { get; }

    public string Name { get; }

    /// <summary>The name for lists without a tree. A name that many folders have comes with the folder it's in.</summary>
    public string Folder { get; private init; } = string.Empty;

    public string ParentPath { get; private init; } = string.Empty;

    /// <summary>Whether this isn't a folder but what's left of one.</summary>
    public bool IsRest { get; private init; }

    public long Items { get; }

    public long Memory { get; }

    public long Size { get; }

    public double Share { get; }

    public string FilesText { get; }

    public string FoldersText { get; }

    public string ItemsText => Texts.Number(Items);

    public string MemoryText => ByteSize.Format(Memory);

    public string SizeText => Size > 0 ? ByteSize.Format(Size) : "–";

    public string ShareText => Texts.Percent(Share);

    public Thickness Indent { get; private init; }

    public bool HasChildren => !IsRest && Node.Children.Count > 0;

    public bool IsRoot => Node.IsRoot && !IsRest;

    public bool IsDrive => IsRoot && FolderPath.IsDrive(Node.Path);

    public bool IsSuggested => Node.Suggestion is not null && !IsRest;

    public bool CanBeExcluded => !Node.IsRoot && !IsRest;

    /// <summary>Whether a folder above is ticked, which excludes this one as well.</summary>
    public bool IsCovered => Parent is { } parent && (parent.IsTicked || parent.IsCovered);

    public bool CanTick => CanBeExcluded && !IsCovered;

    public bool IsExpanded { get; set => Set(ref field, value); }

    public bool IsTicked
    {
        get => field || IsCovered;
        set
        {
            if (CanTick && Set(ref field, value))
                Ticked?.Invoke();
        }
    }

    public static FolderRow Of(FolderNode node, FolderRow? parent, long itemsInIndex)
    {
        var folder = node.Suggestion?.Rule.NameOf(node.Path) == node.Name && FolderPath.ParentOf(node.Path) is { } path ? FolderPath.Combine(FolderPath.NameOf(path), node.Name) : node.Name;
        return new FolderRow(node, parent, node.Name, new IndexCounts(node.Files, node.Folders), node.Memory, node.Size, itemsInIndex)
        {
            Folder = folder,
            ParentPath = node.Path.Length > folder.Length ? node.Path.Substring(0, node.Path.Length - folder.Length) : string.Empty,
            Indent = IndentFor(parent),
        };
    }

    public static FolderRow RestOf(FolderRow row, IReadOnlyList<FolderRow> subfolders, long itemsInIndex)
    {
        var counts = new IndexCounts(row.Node.Files - subfolders.Sum(subfolder => subfolder.Node.Files), row.Node.Folders - subfolders.Sum(subfolder => subfolder.Node.Folders + 1));
        return new FolderRow(row.Node, row, RestName, counts, Math.Max(0, row.Memory - subfolders.Sum(subfolder => subfolder.Memory)), Math.Max(0, row.Size - subfolders.Sum(subfolder => subfolder.Size)), itemsInIndex)
        {
            IsRest = true,
            Indent = IndentFor(row),
        };
    }

    /// <summary>Has to be called when a folder above was ticked or unticked.</summary>
    public void UpdateTick() => Raise(nameof(IsTicked), nameof(CanTick));

    public override string ToString() => Name;

    private static Thickness IndentFor(FolderRow? parent) => new(parent is null ? 0 : parent.Indent.Left + IndentPerLevel, 0, 0, 0);
}
