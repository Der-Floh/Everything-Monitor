namespace EverythingMonitor.Models;

/// <summary>A folder of the index with the larger folders in it. Several folders can share a node if each one only holds the next.</summary>
internal sealed class FolderNode(string name, IndexedFolder folder, long memory, FolderNode? parent)
{
    private readonly List<FolderNode> _children = [];

    public string Name { get; } = name;

    public string Path { get; } = folder.Path;

    public long Files { get; } = folder.Files;

    public long Folders { get; } = folder.Folders;

    public long Items { get; } = folder.Items;

    public long Size { get; } = folder.Size;

    public long Memory { get; } = memory;

    public FolderNode? Parent { get; } = parent;

    public IReadOnlyList<FolderNode> Children => _children;

    /// <summary>Whether it's a drive or folder that Everything indexes on its own.</summary>
    public bool IsRoot => Parent is null;

    public Suggestion? Suggestion { get; init; }

    public FolderNode AddChild(FolderNode child)
    {
        _children.Add(child);
        return child;
    }

    public override string ToString() => $"{Path} ({Items:N0} items)";
}
