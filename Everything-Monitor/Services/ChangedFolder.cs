using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>A folder where something has changed lately.</summary>
internal sealed class ChangedFolder(string path, ChangedFolder? parent)
{
    public string Path { get; } = path;

    public ChangedFolder? Parent { get; } = parent;

    public HashSet<ChangedFolder> Subfolders { get; } = [];

    /// <summary>The changes in the folder and everywhere below it.</summary>
    public ChangeCounts Changes { get; set; }
}
