using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <param name="Session">Nothing if no Everything could be reached.</param>
/// <param name="State">Why it couldn't be reached.</param>
internal sealed record EverythingLookup(EverythingProgram? Program, EverythingSession? Session, MonitorState State);
