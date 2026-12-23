using System.Runtime.InteropServices;

namespace EverythingMonitor.Utils;

/// <summary>The Explorer-style folder dialog, which .NET Framework has no class for.</summary>
internal static class FolderPicker
{
    private const uint PickFolders = 0x20;
    private const uint ForceFileSystem = 0x40;
    private const uint FileSystemPath = 0x80058000;
    private const int Success = 0;

    public static string? Show(IntPtr owner, string title, string? initialFolder)
    {
        var dialog = (IFileOpenDialog)new FileOpenDialog();
        try
        {
            dialog.GetOptions(out var options);
            dialog.SetOptions(options | PickFolders | ForceFileSystem);
            dialog.SetTitle(title);
            if (!string.IsNullOrEmpty(initialFolder) && SHCreateItemFromParsingName(initialFolder!, IntPtr.Zero, typeof(IShellItem).GUID, out var folder) == Success)
                dialog.SetFolder(folder);
            if (dialog.Show(owner) != Success)
                return null;

            dialog.GetResult(out var selected);
            selected.GetDisplayName(FileSystemPath, out var path);
            return path;
        }
        finally
        {
            Marshal.FinalReleaseComObject(dialog);
        }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHCreateItemFromParsingName(string path, IntPtr context, [MarshalAs(UnmanagedType.LPStruct)] Guid interfaceId, out IShellItem item);

    [ComImport]
    [Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")]
    private class FileOpenDialog;

    // The order of the methods is what counts, so those that aren't used are only placeholders.

    [ComImport]
    [Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItem
    {
        void BindToHandler();

        void GetParent();

        void GetDisplayName(uint form, [MarshalAs(UnmanagedType.LPWStr)] out string name);
    }

    [ComImport]
    [Guid("42F85136-DB7E-439C-85F1-E4075D135FC8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IFileOpenDialog
    {
        [PreserveSig]
        int Show(IntPtr owner);

        void SetFileTypes();

        void SetFileTypeIndex();

        void GetFileTypeIndex();

        void Advise();

        void Unadvise();

        void SetOptions(uint options);

        void GetOptions(out uint options);

        void SetDefaultFolder();

        void SetFolder(IShellItem folder);

        void GetFolder();

        void GetCurrentSelection();

        void SetFileName();

        void GetFileName();

        void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string title);

        void SetOkButtonLabel();

        void SetFileNameLabel();

        void GetResult(out IShellItem item);
    }
}
