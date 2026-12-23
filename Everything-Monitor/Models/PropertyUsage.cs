namespace EverythingMonitor.Models;

/// <param name="IsOptional">Whether Everything also works without it.</param>
internal sealed record PropertyUsage(string Name, long DataBytes, long FastSortBytes, bool IsOptional)
{
    public long TotalBytes => DataBytes + FastSortBytes;
}
