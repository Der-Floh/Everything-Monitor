namespace EverythingMonitor.ViewModels;

/// <summary>Something the user has picked to be left out of the index.</summary>
/// <param name="Name">A folder's name, or the title of a suggestion.</param>
/// <param name="Entries">What to add to Everything's exclude list for it.</param>
/// <param name="Folder">The folder, or one of several. Nothing if it isn't in the index anyway.</param>
internal sealed record ExcludeChoice(string Name, IReadOnlyList<string> Entries, string? Folder, long Items, long Memory);
