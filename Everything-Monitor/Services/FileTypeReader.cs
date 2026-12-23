using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal static class FileTypeReader
{
    private const int ShownTypes = 15;

    /// <summary>More than are shown, because the sample can get the order of two similar types wrong.</summary>
    private const int CandidateTypes = 25;

    public static IReadOnlyList<FileTypeUsage> ReadMostCommon(EverythingSession session, IndexCost cost) =>
        [.. cost.Names.MostCommonExtensions(CandidateTypes).Select(extension => Read(session, extension, cost)).Where(type => type.Files > 0).OrderByDescending(type => type.Files).Take(ShownTypes)];

    private static FileTypeUsage Read(EverythingSession session, string extension, IndexCost cost)
    {
        var request = new SearchRequest($"file:ext:\"{extension}\"") { ResultCount = 0, WithTotalSize = true };
        return session.Search(request, results => new FileTypeUsage(extension, results.FileCount, results.TotalSize, cost.OfFileType(extension, results.FileCount)));
    }
}
