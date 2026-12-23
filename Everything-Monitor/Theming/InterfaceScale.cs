using System.Windows;
using System.Windows.Media;

using EverythingMonitor.Controls;

namespace EverythingMonitor.Theming;

/// <summary>Makes text and controls larger or smaller than Windows' own display scaling does.</summary>
internal static class InterfaceScale
{
    private const string TransformKey = "InterfaceScale";

    public static double Factor { get; private set; } = 1;

    public static void Apply(Application application, int percent)
    {
        var factor = percent / 100d;
        if (factor == Factor)
            return;

        Factor = factor;
        var transform = new ScaleTransform(factor, factor);
        transform.Freeze();
        application.Resources[TransformKey] = transform;
        foreach (var window in application.Windows.OfType<FluentWindow>())
            window.ApplyScale();
    }
}
