namespace EverythingMonitor.Models;

/// <summary>A folder with everything below it. The folder itself isn't counted.</summary>
internal sealed record IndexedFolder(string Path, long Files, long Folders, long Size)
{
    public long Items => Files + Folders;
}
