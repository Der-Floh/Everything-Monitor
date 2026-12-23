using EverythingMonitor.Interop;

namespace EverythingMonitor.Models;

/// <param name="Counts">Nothing while Everything is rebuilding its index.</param>
/// <param name="Journal">Nothing if Everything keeps no journal.</param>
internal sealed record LiveValues(ProcessUsage Usage, IndexCounts? Counts, JournalInfo? Journal, JournalActivity? Activity);
