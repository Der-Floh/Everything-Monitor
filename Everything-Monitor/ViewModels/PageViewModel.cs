namespace EverythingMonitor.ViewModels;

internal abstract class PageViewModel(string title, string glyph) : ObservableObject
{
    public event Action<PageViewModel>? Opened;

    public string Title { get; } = title;

    public string Glyph { get; } = glyph;

    public bool IsOpen
    {
        get;
        set
        {
            if (Set(ref field, value) && value)
                Opened?.Invoke(this);
        }
    }
}
