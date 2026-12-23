using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class FileTypesViewModel : PageViewModel
{
    private const string NoExtension = "No extension";

    public FileTypesViewModel(IndexMonitor monitor, ReadingViewModel reading) : base("File types", "\uE8A5")
    {
        Reading = reading;
        monitor.IndexRead += Show;
    }

    public ReadingViewModel Reading { get; }

    public IReadOnlyList<FileTypeRow> Rows { get; private set => Set(ref field, value); } = [];

    public string Description { get; private set => Set(ref field, value); } = "The most common file types in your index.";

    private void Show(IndexSnapshot snapshot)
    {
        var types = snapshot.FileTypes;
        var most = types.Select(type => type.Files).DefaultIfEmpty(1).Max();
        Rows = [.. types.Select(type => new FileTypeRow(
            type.Extension.Length > 0 ? "." + type.Extension.ToLowerInvariant() : NoExtension,
            FileTypeNames.Describe(type.Extension),
            (double)type.Files / most,
            Texts.Percent((double)type.Files / snapshot.Counts.Files),
            Texts.Number(type.Files),
            ByteSize.Format(type.Memory),
            type.Size > 0 ? ByteSize.Format(type.Size) : "–"))];
        Description = types.Count > 0 ? $"The {Texts.Count(types.Count, "file type that's", "file types that are")} most common in your index." : "There are no files in your index.";
    }
}
