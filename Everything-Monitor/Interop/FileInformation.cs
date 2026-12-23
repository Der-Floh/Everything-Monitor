using System.Runtime.InteropServices;

namespace EverythingMonitor.Interop;

internal static class FileInformation
{
    private const uint NormalFile = 0x80;
    private const uint TypeName = 0x400;
    private const uint UseGivenAttributes = 0x10;

    /// <returns>What Explorer shows in its Type column.</returns>
    public static string TypeNameOf(string extension)
    {
        var info = new ShellFileInfo();
        SHGetFileInfo("." + extension, NormalFile, ref info, Marshal.SizeOf<ShellFileInfo>(), TypeName | UseGivenAttributes);
        return info.TypeName ?? string.Empty;
    }

    [DllImport("shell32.dll", EntryPoint = "SHGetFileInfoW", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfo(string path, uint attributes, ref ShellFileInfo info, int size, uint flags);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ShellFileInfo
    {
        public IntPtr Icon;
        public int IconIndex;
        public uint Attributes;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string DisplayName;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
        public string TypeName;
    }
}
