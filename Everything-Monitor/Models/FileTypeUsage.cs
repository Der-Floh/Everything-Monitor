namespace EverythingMonitor.Models;

/// <param name="Extension">Without the dot, and empty for files that have none.</param>
internal sealed record FileTypeUsage(string Extension, long Files, long Size, long Memory);
