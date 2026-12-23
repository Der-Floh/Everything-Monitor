namespace EverythingMonitor.Models;

internal sealed record AboutInfo(string AppVersion, string LicenseText)
{
    public const string ProjectUrl = "https://github.com/Der-Floh/Everything-Monitor";
}
