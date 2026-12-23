using System.Runtime.InteropServices;

namespace EverythingMonitor.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct JournalChange
{
    public ulong JournalId;
    public ulong ChangeId;
    public ulong Timestamp;
    public ulong SourceTimestamp;
    public ulong OldParentDateModified;
    public ulong NewParentDateModified;
    public ulong Size;
    public ulong DateCreated;
    public ulong DateModified;
    public ulong DateAccessed;
    public IntPtr OldPath;
    public nuint OldPathLength;
    public IntPtr OldName;
    public nuint OldNameLength;
    public IntPtr NewPath;
    public nuint NewPathLength;
    public IntPtr NewName;
    public nuint NewNameLength;
    public uint Attributes;
    public JournalChangeType Type;
}
