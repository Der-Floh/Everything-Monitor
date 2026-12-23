namespace EverythingMonitor.Models;

/// <param name="Modified">Including renamed and moved items.</param>
internal readonly record struct ChangeCounts(int Created, int Modified, int Deleted)
{
    public int Total => Created + Modified + Deleted;

    public static ChangeCounts operator +(ChangeCounts left, ChangeCounts right) => new(left.Created + right.Created, left.Modified + right.Modified, left.Deleted + right.Deleted);

    public static ChangeCounts operator -(ChangeCounts left, ChangeCounts right) => new(left.Created - right.Created, left.Modified - right.Modified, left.Deleted - right.Deleted);
}
