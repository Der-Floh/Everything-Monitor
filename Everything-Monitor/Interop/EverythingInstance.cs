namespace EverythingMonitor.Interop;

/// <param name="Name">Empty for the standard instance.</param>
internal sealed record EverythingInstance(string Name, IntPtr Window);
