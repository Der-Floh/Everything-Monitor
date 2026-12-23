# <img src="Assets/icon.svg" width="32" height="32" alt=""> Everything Monitor

A small Windows tool that shows what [Everything](https://www.voidtools.com) costs your PC and which folders cause it. It finds the folders you'll probably never search in, such as package caches and old Windows files, tells you what each one costs, and puts them on Everything's exclude list for you.

<p align="center">
  <img src="Assets/Example-Overview.png" alt="Overview with the memory Everything uses and the largest folders" width="49%">
  <img src="Assets/Example-Folders.png" alt="Folder tree with items, memory and size of each folder" width="49%">
</p>

## Why?

Everything is fast because it keeps its whole index in memory. Every file and folder takes its share, about 75 bytes with the default options, whether you ever look for it or not.

On many PCs, a few folders hold most of these items: update leftovers in `C:\Windows`, the package caches of npm and NuGet, `node_modules`, build output. Some of them also change all the time, and every change makes Everything update its index.

Everything's own numbers under **Tools › Debug › Statistics** are totals. They don't say which folders are behind them. Everything Monitor does.

## Features

- **Overview**: the memory Everything uses, split into folders you may not need, the rest of the index and the program itself. Also CPU, index updates, the largest and the busiest folders.
- **Folders**: where the items of your index are, as a tree, as one list or as a map. Shows each folder's items, memory and size on disk.
- **Exclude list**: suggestions with a reason and with what each one saves. Excludes several folders in one go, shows what is excluded now, and takes a change back with **Undo**.
- **Memory**: memory in use over the last 10 minutes, and what each indexed property costs, such as size or date modified.
- **File types**: the 15 most common types with their files, memory and size on disk.
- **Activity**: index updates per minute and the folders that cause most of them.
- **Indexes**: items and memory of every drive, folder and file list, including drives that aren't connected but still take memory.
- **Statistics**: the values of Everything's Statistics window, sorted by topic. **Copy all** copies them, for example for a support request.
- Goes easy on Everything: reading the live values every 2 seconds takes it about 2 milliseconds of CPU time per second. While the window is minimized, they aren't read at all.
- Never writes to Everything's files: every change goes through Everything itself. The app doesn't go online.
- A Fluent design that follows Windows: light or dark mode, accent color and contrast themes. You can also make text and controls larger or smaller, from 80 to 200 %.
- A single exe of about 650 KB. The Everything SDK is embedded, so there's nothing else to install.

## Requirements

- Windows 10 or 11, 64-bit, with .NET Framework 4.8, which is built into Windows 10 (version 1903 and later) and Windows 11.
- [Everything 1.5](https://www.voidtools.com/downloads/), running in the background. Everything 1.4 and older don't offer these numbers.

## Installation

1. Download the latest build from the [Releases](../../releases/latest) page.
2. Put `Everything-Monitor.exe` in a folder of your choice and run it. There's no installer.

## Usage

### Finding out what fills the index

1. Start the app while Everything is running. It connects by itself and reads the index, which takes a few seconds for some million items.
2. The **Overview** shows the memory in use and how much of it you could save.
3. The **Folders** page has three views:
   - **Tree** shows all folders, drive by drive. Click a folder to open or close it. Folders with a single large subfolder share a line, such as `source\repos`.
   - **Folders** is one list of the folders that matter, without the folders they're in. You see `C:\Windows\WinSxS` once, and not `C:\` and `C:\Windows` as well.
   - **Map** shows the same folders as areas.
4. Type part of a name into the filter, or paste the path of any folder to see what it costs, even if it's too small for the lists.

The details of the selected folder are on the right if the window is wide enough. From there, you can search in it with Everything or open it in Explorer.

| Key | What it does |
| --- | --- |
| `F5` | Reads the index again |
| `Space` | Selects the folder for excluding |
| `←` `→` | Closes or opens a folder of the tree |

### Excluding folders

1. Tick folders on the **Folders** page, or suggestions on the **Exclude list** page. The bar at the bottom adds up what you would save.
2. Click **Exclude selected** and check the list once more.
3. Everything updates its index, which starts after about three seconds and can take a while if the index is large. You can't search in the meantime.
4. The app shows what changed. **Undo** takes the change back.

Nothing is deleted from your disk. Everything just doesn't find these files anymore. To search a folder again, click **Remove** on the **Excluded now** tab.

### Suggestions

The app suggests folders that hardly anyone searches in, as long as they're in your index and large enough to matter. Nothing is selected in advance, and your documents, pictures and cloud folders are never suggested.

| Kind | Folders |
| --- | --- |
| Windows | `WinSxS`, `servicing\LCU`, `SoftwareDistribution`, `Windows.old`, the driver store |
| Packages | npm, Yarn, pnpm, NuGet, Gradle, Maven, Cargo, Go and pip, `.venv`, setup files of Visual Studio |
| Build output | `bin` and `obj` next to a project file, `target` next to `Cargo.toml`, `.vs`, `.next`, `.nuxt`, `.angular`, `.svelte-kit`, `.parcel-cache`, `.turbo` |
| Game engines | `.godot`, `Library` of Unity projects, `Intermediate` and `DerivedDataCache` of Unreal projects |
| Other | `.git`, browser profiles, temporary files, recycle bins |

Names that only one program uses are added as a filter such as `*\node_modules`, which also covers projects you start later. Common names such as `bin` are added folder by folder, so nothing else is left out by accident.

### Settings

| Setting | What it does |
| --- | --- |
| Instance | Which Everything to watch, if you run more than one |
| Ask before excluding | Shows the selected folders once more before Everything drops them |
| Live values | How often memory, CPU, item count and activity are read, from every 500 milliseconds to every minute. You can also turn this off. |
| Folders and file types | Whether they're also read on a timer, and not only at startup and when you click **Refresh** |
| Smallest folder to list | Folders with fewer items are added up in one line |
| UI size | Makes text and controls larger or smaller, from 80 to 200 % |

The settings are stored per Windows user under `%LOCALAPPDATA%\Everything-Monitor\`.

## How it works

### Where the numbers come from

Everything's [SDK](https://www.voidtools.com/support/everything/sdk/) has no function for the values of its Statistics window, so the app combines four sources:

| Source | What it gives |
| --- | --- |
| Everything SDK3 | Items, folders, drives, file types, indexed properties and the index journal |
| Windows | Memory, CPU time and start time of Everything, and its database file |
| A calculation from both | Memory per folder, drive, file type and property |
| Everything's Statistics window | Times for building, updating, loading, saving, searching and sorting |

For the last one, the app opens that window through Everything's own menu command, copies its text and closes it again. Everything goes through its whole index to fill it, so this only happens when you click **Read now**.

The app asks one question at a time and only for properties that Everything has in memory. For anything else, Everything would have to read the disk.

### What an item costs

For every item, Everything keeps this in memory:

```text
length of the name in UTF-8 + 1
+ 8 bytes for the path
+ the size of every indexed property   (8 bytes each for size and dates)
+ 8 bytes for every fast sort
```

With the default options, that's 57 bytes plus the name. The app calculates with the options you've really turned on. In tests with three different indexes, this matched Everything's own statistics to the byte.

Only the length of the names has to be estimated, because reading millions of them would take too long. `IndexSampler` reads 20,000 names spread evenly over the index and uses their average per folder and file type. For a test index of 2.3 million items, the total was 0.3 % off and single folders were at most 3 % off.

### Which folders are listed

`FolderRanking` starts at the drives and works its way down. A folder gives way to its large subfolders if those hold at least 45 % of its items. That's how `WinSxS` ends up in the list instead of `C:\Windows`. Suggested folders always keep their own line. The busiest folders on the **Activity** page are found the same way, with changes instead of items.

### Changing the exclude list

`ExcludeList` never writes to `Everything.ini`. It runs `Everything.exe` with its command line switches `-add-exclude-folder` and `-exclude-folders`, which hand the change to the Everything that's already running.

- There's no switch for removing a single entry, so **Remove** and **Undo** send the whole list without it. All other entries stay as they are.
- Windows limits the length of a command line, and Everything would cut off a longer list in the middle of a path. `ExcludeCommand` splits a long list into several commands and quotes names with commas or semicolons, which would otherwise end an entry.
- The change counts as done once the folders are gone from the index, or once Everything has indexed the drives again.
- Everything only saves the list when it closes or when you confirm its options. Until then, the app remembers its own changes, so **Excluded now** is right in the meantime. As soon as `Everything.ini` is newer, only the file counts.

### The index journal

Everything records every change to its index in a journal. `JournalReader` follows it on a second connection, and `ChangeHistory` counts the changes of the last 30 minutes in every folder. The journal is on by default and keeps the newest changes, up to the size you've set in Everything's options. Everything starts a new one whenever it rebuilds its index, but the app keeps what it has counted.

## Building from source

You need Windows and **Visual Studio 2026** with the **.NET desktop development** workload. The code uses C# 14 features such as the `field` keyword, which older compilers reject. The first build needs internet access to download the Everything SDK.

1. Clone the repository and open `Everything-Monitor.slnx`.
2. Select the **Release** configuration and build. NuGet restores the packages and MSBuild downloads the SDK into `Everything-Monitor\obj\everything-sdk\`.
3. The app is written to `Everything-Monitor\bin\Release\net48\`.

To build from the command line, open a **Developer PowerShell for VS 2026** in the repository folder and run:

```powershell
msbuild Everything-Monitor.slnx -restore -p:Configuration=Release
```

With the .NET 10 SDK or later, `dotnet build -c Release` works too.

[Costura.Fody](https://github.com/Fody/Costura) embeds the NuGet dependencies and the SDK into the exe at build time, so the output folder contains only `Everything-Monitor.exe`, its `.exe.config` and the `.pdb`. Windows can't load a native library from memory, so Costura unpacks `Everything3_x64.dll` to a folder below `%TEMP%\Costura` when the app starts.

The theme package contains the whole theme four times, but the app only needs one copy and the palettes for light, dark and high contrast. `TrimFluentTheme.targets` removes the rest before Costura embeds the library. If an update of the package renames one of the resources it keeps, the build fails and names it.

### Updating the Everything SDK

Change `EverythingSdkVersion` and `EverythingSdkSha256` in `Everything-Monitor/EverythingSdk.targets` and build. The hash is the SHA-256 of `Everything-SDK-<version>.zip` from [voidtools](https://www.voidtools.com/support/everything/sdk/). If you get it wrong, the build fails.

### Adding a suggestion

The suggestions are one list in `Services/SuggestionCatalog.cs`. An entry has a title, a reason, an icon and either fixed places or folder names. A name that's too common to suggest everywhere takes a `Neighbor`, a file that has to be next to the folder.

The **Excluded now** tab uses the same list to tell what kind of folder an entry is and which icon it gets. The words in `KindsByWord`, such as "cache" or "trash", also give an entry its icon, but they're too common to suggest every folder with such a name. All other entries get a plain folder, or a funnel if they contain wildcards.

### Changing the icon

`Assets/icon.svg` is the app icon, and the two icons it's built from are next to it. The exe uses `Everything-Monitor/Resources/Everything-Monitor.ico`, which contains `icon.svg` in 14 sizes from 16 to 256 pixels, without its empty margin.

### Tech stack

| Area | Used |
| --- | --- |
| Language | C# 14 (`LangVersion` latest, nullable reference types) |
| Framework | .NET Framework 4.8, WPF |
| Theme | [PresentationFramework.Fluent](https://github.com/craq47/PresentationFramework.Fluent-NET48) 1.0.0, .NET's Fluent theme for WPF ported to .NET Framework 4.8 |
| Connection to Everything | [Everything SDK3](https://www.voidtools.com/support/everything/sdk/) 3.0.1.12, official x64 build, embedded |
| Compiler support | [PolySharp](https://github.com/Sergio0694/PolySharp) 1.17.1, for C# features that need types .NET Framework lacks |
| Packaging | [Costura.Fody](https://github.com/Fody/Costura) 6.2.0 |
| Native APIs | Memory, CPU time and owner of a process (kernel32, advapi32), Everything's windows, title bar and window frame (user32, dwmapi), folder picker (`IFileOpenDialog`) |

## Troubleshooting

### "Everything isn't running"

The app needs Everything 1.5 in the background. Its search window can stay closed. Click **Start Everything**, or start it yourself, and the app connects within two seconds. If you run several instances, check the **Instance** setting.

### "This Everything is too old"

Only Everything 1.4 or older is running. Install [Everything 1.5](https://www.voidtools.com/downloads/) and start it.

### "Everything doesn't answer"

Everything is running but doesn't let the app connect. Versions before 1.5.0.1419b do that if they run as administrator and the app doesn't. Install the latest version, or click **Restart as administrator**. The advanced option `allow_ipc_pipe` in Everything has to be on, which is the default.

### "Everything didn't take the change"

Everything didn't update its index after a change to the exclude list. If it runs as administrator, click **Restart as administrator** and try again. It then only takes commands from normal programs if its advanced option `allow_window_message_filter_ipc` is on, which is the default. You can always change the list in Everything's own options as well.

### "This list can't be shown"

Everything only tells its exclude list through its settings file, and the app can't read that file, for example because another Windows user started Everything. You can still exclude folders. **Undo** and **Remove** are turned off, because sending an incomplete list would delete your other entries.

### "Everything's index journal is turned off"

The **Activity** page needs the journal. Click **Everything's options** and turn on **Enable journal**. Alpha versions of Everything 1.5 before 1.5.0.1397a don't have a journal that other programs can read.

### Task Manager shows another number

Task Manager shows how much memory is in RAM at the moment. The app shows all the memory Everything has reserved, including parts that Windows has moved to the page file. The **Memory** page shows both.

## Limitations

- Windows 10 and 11, 64-bit only.
- Everything 1.5 only.
- The app looks for `Everything.ini` in the place where Everything normally keeps it. If you start Everything with its `-config` switch, take entries off the exclude list in Everything's own options.
- English user interface only.

## Credits

- [Everything](https://www.voidtools.com) by David Carpenter does all the work of indexing and searching. The app talks to it through the [Everything SDK](https://www.voidtools.com/support/everything/sdk/) (MIT), which is embedded. Everything itself isn't included.
- [PresentationFramework.Fluent](https://github.com/craq47/PresentationFramework.Fluent-NET48) (MIT) by craq47 brings the Fluent theme of [WPF](https://github.com/dotnet/wpf) (MIT) to .NET Framework 4.8.
- [Costura.Fody](https://github.com/Fody/Costura) (MIT) packs all dependencies into the exe.
- [PolySharp](https://github.com/Sergio0694/PolySharp) (MIT) makes current C# features work on .NET Framework.
- The app icon is built from `search` and `signal_cellular_alt` of Google's [Material Symbols](https://fonts.google.com/icons) (Apache License 2.0).

## License

Released under the [MIT License](LICENSE.txt).

This is an independent project. It isn't affiliated with or endorsed by voidtools.
