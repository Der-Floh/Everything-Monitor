using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>Reads and changes Everything's list of excluded folders. It's only changed through Everything itself.</summary>
internal sealed class ExcludeList(EverythingProgram program, EverythingConnection connection, ISettingsStore store, DateTime? everythingStartedAt)
{
    private const string EntriesSetting = "exclude_folders";
    private const string EnabledSetting = "exclude_list_enabled";
    private const string Disabled = "0";

    private static readonly TimeSpan CheckInterval = TimeSpan.FromMilliseconds(50);
    /// <summary>Everything waits for three seconds after the last change before it rebuilds its index.</summary>
    private static readonly TimeSpan LongestWaitForRebuild = TimeSpan.FromSeconds(8);

    public ExcludeListState Read()
    {
        var file = EverythingSettingsFile.Read(program.SettingsPath);
        var entries = FindUnsaved(file.WrittenAt)?.Entries ?? EscapedList.Parse(file.ValueOf(EntriesSetting));
        return new ExcludeListState(file.Exists ? entries : [], file.ValueOf(EnabledSetting) != Disabled, file.Exists);
    }

    /// <param name="indexedFolders">Folders that have to disappear from the index because of the new entries.</param>
    /// <returns>Whether Everything has taken the new entries.</returns>
    public Task<bool> AddAsync(IReadOnlyList<string> entries, IReadOnlyList<string> indexedFolders)
    {
        var current = Read().Entries;
        string[] added = [.. entries.Except(current, StringComparer.OrdinalIgnoreCase)];
        return added.Length > 0
            ? SendAsync(ExcludeCommand.ToAdd(added), [.. current, .. added], session => indexedFolders.All(folder => FolderReader.Find(session, folder) is null))
            : Task.FromResult(true);
    }

    /// <returns>Whether Everything has taken the new list.</returns>
    public async Task<bool> ReplaceAsync(IReadOnlyList<string> entries)
    {
        if (entries.SequenceEqual(Read().Entries))
            return true;

        var lastIndexed = await connection.AskAsync(DriveReader.ReadLastIndexed);
        return await SendAsync(ExcludeCommand.ToReplace(entries), entries, session => DriveReader.ReadLastIndexed(session) != lastIndexed);
    }

    private async Task<bool> SendAsync(IEnumerable<string> commands, IReadOnlyList<string> newEntries, Func<EverythingSession, bool> isApplied)
    {
        foreach (var command in commands)
            await program.RunAsync(command);

        var unsavedBefore = store.UnsavedExcludeList;
        store.UnsavedExcludeList = new UnsavedExcludeList(program.InstanceName, DateTime.UtcNow, newEntries);
        var isTaken = await WaitForRebuildAsync(isApplied);
        if (!isTaken)
            store.UnsavedExcludeList = unsavedBefore;
        return isTaken;
    }

    /// <param name="isApplied">Tells it for a small index, which is rebuilt too quickly to be noticed.</param>
    private async Task<bool> WaitForRebuildAsync(Func<EverythingSession, bool> isApplied)
    {
        for (var giveUpAt = DateTime.Now + LongestWaitForRebuild; DateTime.Now < giveUpAt; await Task.Delay(CheckInterval))
        {
            if (!await IsIndexLoadedAsync())
            {
                while (!await IsIndexLoadedAsync())
                    await Task.Delay(CheckInterval);
                return true;
            }

            if (await connection.AskAsync(isApplied))
                return true;
        }

        return false;
    }

    private Task<bool> IsIndexLoadedAsync() => connection.AskAsync(session => session.IsIndexLoaded());

    /// <summary>Everything reads its settings file when it starts and writes it when it closes, so either one ends the need for the app's own copy.</summary>
    private UnsavedExcludeList? FindUnsaved(DateTime savedAt) =>
        store.UnsavedExcludeList is { } unsaved && unsaved.InstanceName == program.InstanceName && unsaved.SentAt > savedAt && unsaved.SentAt > everythingStartedAt?.ToUniversalTime() ? unsaved : null;
}
