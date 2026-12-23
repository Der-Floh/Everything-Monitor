namespace EverythingMonitor.Services;

internal static class EmbeddedResources
{
    // These names must match the EmbeddedResource LogicalName items in Everything-Monitor.csproj.
    public const string AppLicense = "EverythingMonitor.LICENSE.txt";
    public const string ThirdPartyNotices = "EverythingMonitor.THIRD-PARTY-NOTICES.txt";

    public static string ReadText(string name)
    {
        using var stream = typeof(EmbeddedResources).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The embedded resource '{name}' is missing. Rebuild Everything-Monitor.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
