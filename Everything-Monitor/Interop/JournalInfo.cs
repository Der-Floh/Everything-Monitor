using System.Runtime.InteropServices;

namespace EverythingMonitor.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct JournalInfo
{
    public ulong Id;
    public ulong FirstChangeId;
    public ulong NextChangeId;
    public ulong Size;
    public ulong MaxSize;
}
