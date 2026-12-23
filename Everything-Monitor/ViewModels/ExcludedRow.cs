using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;

namespace EverythingMonitor.ViewModels;

internal sealed class ExcludedRow(string entry, ICommand removeCommand) : ObservableObject
{
    private const string FolderGlyph = "\uE8B7";
    private const string FilterGlyph = "\uE71C";

    public string Entry { get; } = entry;

    public ICommand RemoveCommand { get; } = removeCommand;

    public FolderKind? Kind
    {
        get;
        set
        {
            if (Set(ref field, value))
                Raise(nameof(Glyph), nameof(Description));
        }
    } = ExcludedKinds.Find(entry);

    public string Glyph => Kind?.Glyph ?? (ExcludeFilter.IsFilter(Entry) ? FilterGlyph : FolderGlyph);

    public string Description => (Kind, FilterHint) switch
    {
        ({ } kind, { } hint) => $"{kind.Title}. {hint}.",
        ({ } kind, null) => kind.Title,
        (null, { } hint) => hint,
        _ => "Folder",
    };

    private string? FilterHint => ExcludeFilter.NameIn(Entry) is not null
        ? "A filter, so it covers every folder with this name"
        : ExcludeFilter.IsFilter(Entry) ? "A filter, so it can cover several folders" : null;

    public override string ToString() => Entry;
}
