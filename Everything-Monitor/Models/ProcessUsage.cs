namespace EverythingMonitor.Models;

/// <param name="InUse">The memory that belongs to the process alone, in RAM or in the page file.</param>
/// <param name="InRam">The part of it that's in RAM.</param>
/// <param name="ProcessorTime">What all cores together have worked for the process since it was started.</param>
internal readonly record struct ProcessUsage(DateTime Time, long InUse, long InRam, TimeSpan ProcessorTime);
