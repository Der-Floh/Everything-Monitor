namespace EverythingMonitor.Models;

internal enum MonitorState
{
    Connecting,
    NotRunning,
    TooOld,
    Unreachable,
    LoadingIndex,
    Ready
}
