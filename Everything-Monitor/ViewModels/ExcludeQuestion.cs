using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>The choices the way they're shown once more before Everything gets them.</summary>
internal sealed class ExcludeQuestion(IReadOnlyList<ExcludeChoice> choices)
{
    public string Title { get; } = choices.Count == 1 ? $"Exclude “{choices[0].Name}”?" : $"Exclude these {choices.Count:N0} from the index?";

    public string Text { get; } = $"Everything won't find {(choices.Count == 1 ? "its" : "their")} files anymore. Nothing is deleted from your disk, and you can undo this at any time.";

    public IReadOnlyList<ValueRow> Rows { get; } = [.. choices.Select(choice => new ValueRow(string.Join(", ", choice.Entries), choice.Memory > 0 ? ByteSize.Format(choice.Memory) : string.Empty))];
}
