namespace EverythingMonitor.ViewModels;

/// <summary>A folder with a number, as a line of a short list.</summary>
/// <param name="Share">The length of its bar compared to the longest one.</param>
internal sealed record PathRow(string ParentPath, string Folder, string FullPath, double Share, string Value);
