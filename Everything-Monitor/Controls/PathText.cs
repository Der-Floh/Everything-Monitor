using System.Windows;
using System.Windows.Controls;

namespace EverythingMonitor.Controls;

/// <summary>A folder with its path in front of it. If there's too little space, the path is shortened and the folder stays readable.</summary>
internal sealed class PathText : Control
{
    public static readonly DependencyProperty ParentPathProperty =
        DependencyProperty.Register(nameof(ParentPath), typeof(string), typeof(PathText), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty FolderProperty =
        DependencyProperty.Register(nameof(Folder), typeof(string), typeof(PathText), new PropertyMetadata(string.Empty));

    public PathText()
    {
        SetResourceReference(StyleProperty, typeof(PathText));
    }

    public string ParentPath
    {
        get => (string)GetValue(ParentPathProperty);
        set => SetValue(ParentPathProperty, value);
    }

    public string Folder
    {
        get => (string)GetValue(FolderProperty);
        set => SetValue(FolderProperty, value);
    }
}
