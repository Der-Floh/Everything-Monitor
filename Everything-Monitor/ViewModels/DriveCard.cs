using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>A drive, folder or file list that Everything has indexed.</summary>
internal sealed class DriveCard(IndexedDrive drive, long itemsInIndex)
{
    private const string FileListType = "File List";
    private const string DriveGlyph = "\uEDA2";
    private const string FolderGlyph = "\uE8B7";

    public string Glyph { get; } = FolderPath.IsDrive(drive.Path) ? DriveGlyph : FolderGlyph;

    public string Title { get; } = drive.Label.Length > 0 ? $"{drive.Label} ({drive.Path})" : drive.Path;

    public string TypeText { get; } = drive.IndexType == FileListType ? "File list" : $"{drive.IndexType} index";

    public double Share { get; } = itemsInIndex > 0 ? (double)drive.Counts.Items / itemsInIndex : 0;

    public string ShareText => $"{Texts.Percent(Share)} of the index";

    public string FilesText { get; } = Texts.Number(drive.Counts.Files);

    public string FoldersText { get; } = Texts.Number(drive.Counts.Folders);

    public string MemoryText { get; } = ByteSize.Format(drive.Memory);

    public string SizeText { get; } = drive.Size > 0 ? ByteSize.Format(drive.Size) : "–";

    public string IndexedText { get; } = drive.IndexedAt is { } time ? Texts.SingleMoment(time) : "–";

    /// <summary>Whether Everything can reach it. It doesn't say so for every kind of index.</summary>
    public bool IsOnline { get; } = drive.IsOnline == true;

    public bool IsOffline { get; } = drive.IsOnline == false;

    public string OfflineHint => $"Everything keeps the index of a drive that isn't connected, so it still takes {MemoryText} of memory. Remove the drive in Everything's options if you don't search it.";
}
