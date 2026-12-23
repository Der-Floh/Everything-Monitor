using Microsoft.Win32.SafeHandles;

namespace EverythingMonitor.Interop;

internal sealed class ClientHandle() : SafeHandleZeroOrMinusOneIsInvalid(ownsHandle: true)
{
    protected override bool ReleaseHandle() => Everything3.DestroyClient(handle);
}

internal sealed class SearchStateHandle() : SafeHandleZeroOrMinusOneIsInvalid(ownsHandle: true)
{
    protected override bool ReleaseHandle() => Everything3.DestroySearchState(handle);
}

internal sealed class ResultListHandle() : SafeHandleZeroOrMinusOneIsInvalid(ownsHandle: true)
{
    protected override bool ReleaseHandle() => Everything3.DestroyResultList(handle);
}
