namespace EverythingMonitor.Controls;

internal static class AxisScale
{
    private const double Base = 10;
    private static readonly double[] Steps = [1, 2, 3, 4, 5, 6, 8, 10];

    /// <returns>A round number that's at least as large as the value, and whose half is round as well.</returns>
    public static double RoundUp(double value)
    {
        var magnitude = Math.Pow(Base, Math.Floor(Math.Log10(value)));
        return Steps.First(step => step * magnitude >= value) * magnitude;
    }
}
