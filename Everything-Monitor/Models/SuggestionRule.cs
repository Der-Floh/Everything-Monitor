using EverythingMonitor.Utils;

namespace EverythingMonitor.Models;

/// <summary>A kind of folder that hardly anyone searches in.</summary>
/// <param name="Reason">Tells what the folder holds, or that it comes back by itself.</param>
internal sealed record SuggestionRule(string Title, string Reason, string Glyph) : FolderKind(Title, Glyph)
{
    /// <summary>Folders with these names, wherever they are.</summary>
    public IReadOnlyList<string> Names { get; init; } = [];

    /// <summary>What has to be next to a folder with one of the <see cref="Names"/>, if the name alone says too little.</summary>
    public NeighborFile? Neighbor { get; init; }

    /// <summary>Folders at fixed places, with environment variables.</summary>
    public IReadOnlyList<string> Places { get; init; } = [];

    /// <returns>Which of the <see cref="Names"/> the folder has, if any.</returns>
    public string? NameOf(string path) => Names.FirstOrDefault(name => string.Equals(name, FolderPath.NameOf(path), StringComparison.OrdinalIgnoreCase));
}
