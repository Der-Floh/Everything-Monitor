namespace EverythingMonitor.Interop;

internal enum JournalChangeType : byte
{
    None,
    FolderCreated,
    FolderDeleted,
    FolderRenamed,
    FolderMoved,
    FolderModified,
    FileCreated,
    FileDeleted,
    FileRenamed,
    FileMoved,
    FileModified
}
