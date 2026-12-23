using System.Runtime.InteropServices;
using System.Text;

using EverythingMonitor.Interop;

namespace EverythingMonitor.Services;

/// <summary>A connection to Everything through its SDK. It answers one question at a time.</summary>
internal sealed class EverythingSession : IDisposable
{
    private const int LongestText = 64 * 1024;

    private readonly ClientHandle _client;
    private readonly byte[] _buffer = new byte[LongestText];

    private EverythingSession(ClientHandle client)
    {
        _client = client;
        Version = new Version(Everything3.GetMajorVersion(client), Everything3.GetMinorVersion(client), Everything3.GetRevision(client), Everything3.GetBuildNumber(client));
    }

    public Version Version { get; }

    public static EverythingSession? TryConnect(string instanceName)
    {
        var client = Everything3.Connect(instanceName);
        if (!client.IsInvalid)
            return new EverythingSession(client);

        client.Dispose();
        return null;
    }

    /// <summary>Whether the index is ready. While Everything rebuilds it, every search has to wait for the end.</summary>
    public bool IsIndexLoaded()
    {
        var isLoaded = Everything3.IsDatabaseLoaded(_client);
        if (!isLoaded)
            ThrowIfDisconnected();
        return isLoaded;
    }

    public T Search<T>(SearchRequest request, Func<SearchResults, T> read)
    {
        using var search = Everything3.CreateSearchState();
        Everything3.SetSearchText(search, request.Text);
        Everything3.SetSearchRequestTotalSize(search, request.WithTotalSize);
        Everything3.SetSearchViewportOffset(search, (nuint)request.FirstResult);
        Everything3.SetSearchViewportCount(search, (nuint)request.ResultCount);
        if (request.SortAscendingBy is { } ascending)
            Everything3.AddSearchSort(search, ascending, ascending: true);
        if (request.SortDescendingBy is { } descending)
            Everything3.AddSearchSort(search, descending, ascending: false);
        foreach (var property in request.Properties)
            Everything3.AddSearchPropertyRequest(search, property);
        foreach (var property in request.FormattedProperties)
            Everything3.AddSearchPropertyRequestFormatted(search, property);

        using var results = Everything3.Search(_client, search);
        if (!results.IsInvalid)
            return read(new SearchResults(results, request.Properties, _buffer));

        ThrowIfDisconnected();
        throw new InvalidOperationException($"Everything rejected the search \"{request.Text}\" (error 0x{Marshal.GetLastWin32Error():X}).");
    }

    public string NameOf(PropertyId property) => Encoding.UTF8.GetString(_buffer, 0, (int)Everything3.GetPropertyName(_client, property, _buffer, LongestText));

    public PropertyType TypeOf(PropertyId property) => Everything3.GetPropertyType(_client, property);

    public bool IsIndexed(PropertyId property) => Everything3.IsPropertyIndexed(_client, property);

    public bool HasFastSort(PropertyId property) => Everything3.IsPropertyFastSort(_client, property);

    /// <returns>Nothing if Everything keeps no journal.</returns>
    public JournalInfo? ReadJournalInfo() => Everything3.GetJournalInfo(_client, out var info) ? info : null;

    /// <summary>Hands out the stored changes and then every new one, until <see cref="Stop"/> is called or the connection ends.</summary>
    public void FollowJournal(ulong journalId, ulong firstChangeId, JournalFields fields, Everything3.JournalCallback callback) =>
        Everything3.ReadJournal(_client, journalId, firstChangeId, fields, IntPtr.Zero, callback);

    /// <summary>Ends a question that is still waiting for its answer. The session can't be used anymore after that.</summary>
    public void Stop() => Everything3.ShutdownClient(_client);

    public void Dispose() => _client.Dispose();

    private static void ThrowIfDisconnected()
    {
        if (Marshal.GetLastWin32Error() is var error && SdkError.IsConnectionLost(error))
            throw new EverythingUnavailableException();
    }
}
