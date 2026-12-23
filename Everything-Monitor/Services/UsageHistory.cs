using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal sealed class UsageHistory
{
    public static readonly TimeSpan Length = TimeSpan.FromMinutes(10);

    private readonly List<ProcessUsage> _samples = [];

    public IReadOnlyList<ProcessUsage> Samples => [.. _samples];

    /// <summary>The time from the first to the last sample.</summary>
    public TimeSpan Covered => _samples.Count > 0 ? _samples[_samples.Count - 1].Time - _samples[0].Time : TimeSpan.Zero;

    /// <summary>How much of all processor cores Everything has used on average.</summary>
    public double ProcessorShare
    {
        get
        {
            if (_samples.Count < 2)
                return 0;

            var (first, last) = (_samples[0], _samples[_samples.Count - 1]);
            return (last.ProcessorTime - first.ProcessorTime).TotalSeconds / (last.Time - first.Time).TotalSeconds / Environment.ProcessorCount;
        }
    }

    public void Add(ProcessUsage usage)
    {
        _samples.RemoveAll(sample => sample.Time < usage.Time - Length);
        _samples.Add(usage);
    }

    public void Clear() => _samples.Clear();
}
