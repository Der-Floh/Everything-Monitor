namespace EverythingMonitor.Services;

internal sealed class EverythingUnavailableException() : Exception("The connection to Everything was lost.");
