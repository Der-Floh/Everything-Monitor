using System.Runtime.InteropServices;

namespace EverythingMonitor.Interop;

internal static class Everything3
{
    private const string Library = "Everything3_x64";

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public delegate bool JournalCallback(IntPtr userData, in JournalChange change);

    [DllImport(Library, EntryPoint = "Everything3_ConnectW", CharSet = CharSet.Unicode)]
    public static extern ClientHandle Connect(string? instanceName);

    [DllImport(Library, EntryPoint = "Everything3_ShutdownClient")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool ShutdownClient(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_DestroyClient")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool DestroyClient(IntPtr client);

    [DllImport(Library, EntryPoint = "Everything3_GetMajorVersion")]
    public static extern int GetMajorVersion(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_GetMinorVersion")]
    public static extern int GetMinorVersion(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_GetRevision")]
    public static extern int GetRevision(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_GetBuildNumber")]
    public static extern int GetBuildNumber(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_IsDBLoaded", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsDatabaseLoaded(ClientHandle client);

    [DllImport(Library, EntryPoint = "Everything3_GetPropertyCanonicalNameUTF8")]
    public static extern nuint GetPropertyName(ClientHandle client, PropertyId property, [Out] byte[] name, nuint capacity);

    [DllImport(Library, EntryPoint = "Everything3_GetPropertyType")]
    public static extern PropertyType GetPropertyType(ClientHandle client, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_IsPropertyIndexed")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsPropertyIndexed(ClientHandle client, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_IsPropertyFastSort")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsPropertyFastSort(ClientHandle client, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_CreateSearchState")]
    public static extern SearchStateHandle CreateSearchState();

    [DllImport(Library, EntryPoint = "Everything3_DestroySearchState")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool DestroySearchState(IntPtr search);

    [DllImport(Library, EntryPoint = "Everything3_SetSearchTextW", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetSearchText(SearchStateHandle search, string text);

    [DllImport(Library, EntryPoint = "Everything3_AddSearchSort")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool AddSearchSort(SearchStateHandle search, PropertyId property, [MarshalAs(UnmanagedType.Bool)] bool ascending);

    [DllImport(Library, EntryPoint = "Everything3_AddSearchPropertyRequest")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool AddSearchPropertyRequest(SearchStateHandle search, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_AddSearchPropertyRequestFormatted")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool AddSearchPropertyRequestFormatted(SearchStateHandle search, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_SetSearchRequestTotalSize")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetSearchRequestTotalSize(SearchStateHandle search, [MarshalAs(UnmanagedType.Bool)] bool request);

    [DllImport(Library, EntryPoint = "Everything3_SetSearchViewportOffset")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetSearchViewportOffset(SearchStateHandle search, nuint offset);

    [DllImport(Library, EntryPoint = "Everything3_SetSearchViewportCount")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetSearchViewportCount(SearchStateHandle search, nuint count);

    [DllImport(Library, EntryPoint = "Everything3_Search", SetLastError = true)]
    public static extern ResultListHandle Search(ClientHandle client, SearchStateHandle search);

    [DllImport(Library, EntryPoint = "Everything3_DestroyResultList")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool DestroyResultList(IntPtr results);

    [DllImport(Library, EntryPoint = "Everything3_GetResultListFolderCount")]
    public static extern nuint GetFolderCount(ResultListHandle results);

    [DllImport(Library, EntryPoint = "Everything3_GetResultListFileCount")]
    public static extern nuint GetFileCount(ResultListHandle results);

    [DllImport(Library, EntryPoint = "Everything3_GetResultListTotalSize")]
    public static extern ulong GetTotalSize(ResultListHandle results);

    [DllImport(Library, EntryPoint = "Everything3_GetResultListViewportCount")]
    public static extern nuint GetViewportCount(ResultListHandle results);

    [DllImport(Library, EntryPoint = "Everything3_GetResultListPropertyRequestValueType")]
    public static extern PropertyValueType GetRequestValueType(ResultListHandle results, nuint requestIndex);

    [DllImport(Library, EntryPoint = "Everything3_IsFolderResult")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsFolder(ResultListHandle results, nuint index);

    [DllImport(Library, EntryPoint = "Everything3_GetResultPropertyTextUTF8")]
    public static extern nuint GetText(ResultListHandle results, nuint index, PropertyId property, [Out] byte[] text, nuint capacity);

    [DllImport(Library, EntryPoint = "Everything3_GetResultPropertyTextFormattedUTF8")]
    public static extern nuint GetFormattedText(ResultListHandle results, nuint index, PropertyId property, [Out] byte[] text, nuint capacity);

    [DllImport(Library, EntryPoint = "Everything3_GetResultPropertyBYTE")]
    public static extern byte GetByte(ResultListHandle results, nuint index, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_GetResultPropertyUINT64")]
    public static extern ulong GetUInt64(ResultListHandle results, nuint index, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_GetResultPropertySIZE_T")]
    public static extern nuint GetCount(ResultListHandle results, nuint index, PropertyId property);

    [DllImport(Library, EntryPoint = "Everything3_GetJournalInfo")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetJournalInfo(ClientHandle client, out JournalInfo info);

    [DllImport(Library, EntryPoint = "Everything3_ReadJournalW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool ReadJournal(ClientHandle client, ulong journalId, ulong firstChangeId, JournalFields fields, IntPtr userData, JournalCallback callback);
}
