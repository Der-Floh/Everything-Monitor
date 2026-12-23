using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <param name="Most">The changes in the busiest folder.</param>
/// <param name="All">The changes in all folders.</param>
internal sealed record ActivityRow(FolderActivity Activity, int Most, int All)
{
    private const string OtherFolders = "All other folders";

    /// <summary>Whether this stands for all folders that aren't listed.</summary>
    public bool IsOthers => Activity.Path is null;

    public string FullPath => Activity.Path ?? OtherFolders;

    public string Folder => Activity.Path is { } path ? FolderPath.NameOf(path) : OtherFolders;

    public string ParentPath => FullPath.Substring(0, FullPath.Length - Folder.Length);

    /// <summary>The share compared to the busiest folder.</summary>
    public double BarLength => (double)Activity.Changes.Total / Most;

    public string ShareText => Texts.Percent((double)Activity.Changes.Total / All);

    public string TotalText => Texts.Number(Activity.Changes.Total);

    public string CreatedText => Texts.Number(Activity.Changes.Created);

    public string ModifiedText => Texts.Number(Activity.Changes.Modified);

    public string DeletedText => Texts.Number(Activity.Changes.Deleted);

    public static IReadOnlyList<ActivityRow> ListOf(IReadOnlyList<FolderActivity> folders)
    {
        var most = folders.Select(folder => folder.Changes.Total).DefaultIfEmpty().Max();
        var all = folders.Sum(folder => folder.Changes.Total);
        return [.. folders.Select(folder => new ActivityRow(folder, most, all))];
    }

    public override string ToString() => $"{FullPath}: {TotalText}";
}
