namespace EverythingMonitor.Models;

/// <param name="Search">Finds the files with Everything's search syntax.</param>
/// <param name="FoldersUp">How many folders deeper than the neighbor the file is.</param>
internal sealed record NeighborFile(string Search, int FoldersUp = 0);
