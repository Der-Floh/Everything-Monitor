using System.Runtime.InteropServices;

namespace EverythingMonitor.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct ProcessMemory
{
    public int Size;
    public uint PageFaultCount;
    public nuint PeakWorkingSet;
    public nuint WorkingSet;
    public nuint PeakPagedPool;
    public nuint PagedPool;
    public nuint PeakNonPagedPool;
    public nuint NonPagedPool;
    public nuint CommitCharge;
    public nuint PeakCommitCharge;
    public nuint PrivateUsage;
    public nuint PrivateWorkingSet;
    public ulong SharedCommit;
}
