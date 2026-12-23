using EverythingMonitor.Services;

namespace EverythingMonitor.Models;

/// <param name="Drives">The folder tree, drive by drive.</param>
internal sealed record IndexSnapshot(
    DateTime ReadAt,
    IndexCounts Counts,
    IndexCost Cost,
    IReadOnlyList<IndexedDrive> Indexes,
    IReadOnlyList<FolderNode> Drives,
    IReadOnlyList<FolderNode> LargestFolders,
    IReadOnlyList<Suggestion> Suggestions,
    IReadOnlyList<FileTypeUsage> FileTypes);
