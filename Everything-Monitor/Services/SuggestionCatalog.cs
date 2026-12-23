using System.Text.RegularExpressions;

using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal static class SuggestionCatalog
{
    private const string WindowsGlyph = "\uE770";
    private const string PackageGlyph = "\uE7B8";
    private const string BuildGlyph = "\uEC7A";
    private const string CodeGlyph = "\uE943";
    private const string GameGlyph = "\uE7FC";
    private const string BrowserGlyph = "\uE774";
    private const string TemporaryGlyph = "\uE81C";
    private const string RecycleBinGlyph = "\uE74D";

    public static IReadOnlyList<SuggestionRule> Rules { get; } =
    [
        new("Windows component store", "Copies of system files that Windows keeps for updates and repairs.", WindowsGlyph) { Places = [@"%SystemRoot%\WinSxS"] },
        new("Windows update packages", "Files of updates that are already installed.", WindowsGlyph) { Places = [@"%SystemRoot%\servicing\LCU"] },
        new("Windows Update downloads", "Installers of recent updates.", WindowsGlyph) { Places = [@"%SystemRoot%\SoftwareDistribution"] },
        new("Previous Windows version", "Left over from an upgrade.", WindowsGlyph) { Places = [@"%SystemDrive%\Windows.old"] },
        new("Driver packages", "Copies of drivers that Windows keeps for repairs.", WindowsGlyph) { Places = [@"%SystemRoot%\System32\DriverStore"] },
        new("Visual Studio setup packages", "Installers that Visual Studio keeps for repairs.", PackageGlyph) { Places = [@"%ProgramData%\Microsoft\VisualStudio\Packages"] },

        new("npm packages", "npm install brings them back.", PackageGlyph) { Names = ["node_modules"] },
        new("npm download cache", "npm fills it again by itself.", PackageGlyph) { Places = [@"%LocalAppData%\npm-cache", @"%AppData%\npm-cache"] },
        new("Yarn and pnpm caches", "Yarn and pnpm fill them again by themselves.", PackageGlyph) { Places = [@"%LocalAppData%\Yarn\Cache", @"%LocalAppData%\pnpm\store", @"%LocalAppData%\pnpm-cache"] },
        new("NuGet packages", "Visual Studio downloads them again when a project needs them.", PackageGlyph) { Places = [@"%NUGET_PACKAGES%", @"%UserProfile%\.nuget\packages"] },
        new("Gradle cache", "Gradle downloads it again when a build needs it.", PackageGlyph) { Places = [@"%UserProfile%\.gradle"] },
        new("Maven packages", "Maven downloads them again when a build needs them.", PackageGlyph) { Places = [@"%UserProfile%\.m2\repository"] },
        new("Cargo packages", "Cargo downloads them again when a build needs them.", PackageGlyph) { Places = [@"%UserProfile%\.cargo\registry"] },
        new("Go packages", "Go downloads them again when a build needs them.", PackageGlyph) { Places = [@"%UserProfile%\go\pkg"] },
        new("Python environments", "Packages that pip can install again.", PackageGlyph) { Names = [".venv"] },
        new("Python caches", "Python and pip fill them again by themselves.", PackageGlyph) { Names = ["__pycache__"], Places = [@"%LocalAppData%\pip\cache"] },

        new("Build output", "Every build creates it again.", BuildGlyph) { Names = ["bin", "obj"], Neighbor = new("ext:csproj;vbproj;fsproj;vcxproj;sqlproj;wixproj") },
        new("Rust build output", "Every build creates it again.", BuildGlyph) { Names = ["target"], Neighbor = new("wfn:Cargo.toml") },
        new("Web build caches", "Every build creates them again.", BuildGlyph) { Names = [".next", ".nuxt", ".angular", ".svelte-kit", ".parcel-cache", ".turbo"] },
        new("Visual Studio caches", "Visual Studio creates them again when you open the solution.", BuildGlyph) { Names = [".vs"] },
        new("Git data", "History and settings of your repositories.", CodeGlyph) { Names = [".git"] },

        new("Godot import cache", "Godot creates it again when you open the project.", GameGlyph) { Names = [".godot"] },
        new("Unity import cache", "Unity creates it again when you open the project.", GameGlyph) { Names = ["Library"], Neighbor = new("wfn:ProjectVersion.txt", FoldersUp: 1) },
        new("Unreal build files", "Unreal creates them again when you open the project.", GameGlyph) { Names = ["Intermediate", "DerivedDataCache"], Neighbor = new("ext:uproject") },

        new("Browser data", "Caches and profiles that change all the time.", BrowserGlyph)
        {
            Places =
            [
                @"%LocalAppData%\Google\Chrome\User Data",
                @"%LocalAppData%\Microsoft\Edge\User Data",
                @"%LocalAppData%\Mozilla\Firefox\Profiles",
                @"%AppData%\Mozilla\Firefox\Profiles",
                @"%LocalAppData%\BraveSoftware\Brave-Browser\User Data",
                @"%LocalAppData%\Vivaldi\User Data",
                @"%AppData%\Opera Software",
            ],
        },
        new("Temporary files", "Short-lived files of your programs.", TemporaryGlyph) { Places = [@"%LocalAppData%\Temp", "%Temp%", @"%SystemRoot%\Temp"] },
        new("Recycle bins", "Deleted files you can still restore.", RecycleBinGlyph) { Names = ["$Recycle.Bin"] },
    ];

    /// <summary>
    /// What a word in the name of a folder tells about it. That's enough for an icon, but too little to suggest the
    /// folder. The short words have to stand alone, or "Templates" would count as "temp".
    /// </summary>
    public static IReadOnlyList<(Regex Word, FolderKind Kind)> KindsByWord { get; } =
    [
        (IgnoringCase("cache"), new("Cache", TemporaryGlyph)),
        (IgnoringCase("(?<![a-z])(temp|tmp|temporary)(?![a-z])"), new("Temporary files", TemporaryGlyph)),
        (IgnoringCase("recycle|trash"), new("Recycle bin", RecycleBinGlyph)),
    ];

    private static Regex IgnoringCase(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}
