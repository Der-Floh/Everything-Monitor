namespace EverythingMonitor.Models;

/// <summary>Which Everything to watch. The standard instance has an empty name.</summary>
internal sealed record InstanceChoice(bool IsAutomatic, string Name)
{
    public static InstanceChoice Automatic { get; } = new(true, string.Empty);

    public bool Includes(string instanceName) => IsAutomatic || string.Equals(Name, instanceName, StringComparison.OrdinalIgnoreCase);
}
