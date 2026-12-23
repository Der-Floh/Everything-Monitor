namespace EverythingMonitor.Models;

/// <param name="Path">Nothing for all other folders together.</param>
internal sealed record FolderActivity(string? Path, ChangeCounts Changes);
