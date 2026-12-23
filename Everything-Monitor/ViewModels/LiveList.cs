using System.Collections.ObjectModel;

namespace EverythingMonitor.ViewModels;

/// <summary>Rows that are refreshed all the time. They're updated in place, which keeps their tooltips open and costs little.</summary>
internal sealed class LiveList<T> : ObservableCollection<T>
{
    public void Update(IReadOnlyList<T> rows)
    {
        for (var i = 0; i < Math.Min(Count, rows.Count); i++)
        {
            if (!Equals(this[i], rows[i]))
                this[i] = rows[i];
        }

        foreach (var row in rows.Skip(Count))
            Add(row);
        while (Count > rows.Count)
            RemoveAt(Count - 1);
    }
}
