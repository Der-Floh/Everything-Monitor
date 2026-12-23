namespace EverythingMonitor.Models;

internal readonly record struct IndexCounts(long Files, long Folders)
{
    public long Items => Files + Folders;
}
