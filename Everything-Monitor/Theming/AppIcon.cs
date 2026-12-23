using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EverythingMonitor.Theming;

/// <summary>The icon of the exe, read from there so it isn't embedded a second time.</summary>
internal static class AppIcon
{
    private const int ApplicationIconId = 32512;
    private const uint IconImage = 1;

    /// <summary>The sizes in Everything-Monitor.ico.</summary>
    private static readonly int[] Sizes = [16, 20, 24, 28, 30, 32, 36, 40, 48, 60, 64, 72, 96, 256];

    /// <returns>The icon in this size or the next larger one, because WPF scales it better than Windows would.</returns>
    public static ImageSource Load(int pixelSize)
    {
        var size = Sizes.Where(available => available >= pixelSize).DefaultIfEmpty(Sizes.Max()).First();
        var icon = LoadImage(GetModuleHandle(null), ApplicationIconId, IconImage, size, size, 0);
        try
        {
            var image = Imaging.CreateBitmapSourceFromHIcon(icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            image.Freeze();
            return image;
        }
        finally
        {
            DestroyIcon(icon);
        }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    [DllImport("user32.dll", EntryPoint = "LoadImageW")]
    private static extern IntPtr LoadImage(IntPtr module, nint name, uint type, int width, int height, uint flags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr icon);
}
