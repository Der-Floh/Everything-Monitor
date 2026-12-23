namespace EverythingMonitor.Interop;

[Flags]
internal enum JournalFields : uint
{
    ChangeId = 0x1,
    Timestamp = 0x2,
    OldPath = 0x10,
}
