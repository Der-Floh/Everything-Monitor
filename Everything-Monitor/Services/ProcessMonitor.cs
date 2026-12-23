using System.Runtime.InteropServices;

using EverythingMonitor.Interop;
using EverythingMonitor.Models;

using Microsoft.Win32.SafeHandles;

namespace EverythingMonitor.Services;

internal sealed class ProcessMonitor(int processId) : IDisposable
{
    private readonly SafeProcessHandle _process = NativeMethods.OpenProcess(NativeMethods.QueryLimitedInformation, false, processId);

    public DateTime? StartedAt => NativeMethods.GetProcessTimes(_process, out var created, out _, out _, out _) ? DateTime.FromFileTime(created) : null;

    /// <returns>Nothing once the process has ended.</returns>
    public ProcessUsage? Read()
    {
        if (ReadMemory() is not { } memory || !NativeMethods.GetProcessTimes(_process, out _, out _, out var kernel, out var user))
            return null;

        var inUse = (long)memory.CommitCharge;
        // Older versions of Windows 10 only tell the memory including what's shared with other processes.
        var inRam = (long)(memory.PrivateWorkingSet > 0 ? memory.PrivateWorkingSet : memory.WorkingSet);
        return new ProcessUsage(DateTime.Now, inUse, Math.Min(inUse, inRam), TimeSpan.FromTicks(kernel + user));
    }

    public void Dispose() => _process.Dispose();

    private ProcessMemory? ReadMemory()
    {
        var sizeWithoutPrivateWorkingSet = (int)Marshal.OffsetOf<ProcessMemory>(nameof(ProcessMemory.PrivateWorkingSet));
        var memory = new ProcessMemory { Size = Marshal.SizeOf<ProcessMemory>() };
        return NativeMethods.GetProcessMemoryInfo(_process, ref memory, memory.Size) || NativeMethods.GetProcessMemoryInfo(_process, ref memory, sizeWithoutPrivateWorkingSet) ? memory : null;
    }
}
