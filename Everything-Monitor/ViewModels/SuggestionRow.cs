using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class SuggestionRow(Suggestion suggestion) : ObservableObject
{
    private const int MaxPathsInToolTip = 12;

    public event Action? Ticked;

    public Suggestion Suggestion { get; } = suggestion;

    public string Title => Suggestion.Rule.Title;

    public string Glyph => Suggestion.Rule.Glyph;

    /// <summary>Where it is, or the names if it's found in many places.</summary>
    public string Location => Suggestion.Paths.Count > 1 && Suggestion.Rule.Neighbor is not null ? string.Join(", ", Suggestion.Rule.Names) : string.Join(", ", Suggestion.Entries);

    public string Reason => Suggestion.Paths.Count > 1 ? $"{Suggestion.Paths.Count:N0} places. {Suggestion.Rule.Reason}" : Suggestion.Rule.Reason;

    public string ItemsText => Texts.Items(Suggestion.Items);

    public string MemoryText => ByteSize.Format(Suggestion.Memory);

    public string ToolTip
    {
        get
        {
            var others = Suggestion.Paths.Count - MaxPathsInToolTip;
            var paths = Suggestion.Paths.Take(MaxPathsInToolTip);
            return string.Join(Environment.NewLine, others > 0 ? paths.Append($"and {others:N0} more") : paths);
        }
    }

    public bool IsTicked
    {
        get;
        set
        {
            if (Set(ref field, value))
                Ticked?.Invoke();
        }
    }

    public override string ToString() => Title;
}
