namespace EverythingMonitor.Interop;

internal static class SdkError
{
    private const uint PipeNotFound = 0xE0000002;
    private const uint Disconnected = 0xE0000003;
    private const uint ShutDown = 0xE000000C;

    public static bool IsConnectionLost(int error) => (uint)error is PipeNotFound or Disconnected or ShutDown;
}
