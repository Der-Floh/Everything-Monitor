namespace EverythingMonitor.ViewModels;

/// <param name="BarLength">The share compared to the most common type.</param>
internal sealed record FileTypeRow(string Extension, string Description, double BarLength, string ShareText, string FilesText, string MemoryText, string SizeText);
