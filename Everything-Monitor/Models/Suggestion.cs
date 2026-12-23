namespace EverythingMonitor.Models;

/// <summary>Folders of one kind that could be left out of the index, with what that would save.</summary>
/// <param name="Entries">What to add to the exclude list: paths, or filters like *\node_modules.</param>
/// <param name="Items">Including the folders themselves.</param>
internal sealed record Suggestion(SuggestionRule Rule, IReadOnlyList<string> Entries, IReadOnlyList<string> Paths, long Items, long Memory);
