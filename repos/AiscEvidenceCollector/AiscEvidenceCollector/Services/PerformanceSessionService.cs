using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class PerformanceSessionService
{
    private readonly List<PerformanceSessionSnapshot>
        _sessions = new();

    public void Add(
        PerformanceSessionSnapshot snapshot)
    {
        _sessions.Add(snapshot);
    }

    public double GetPeakCommitted()
    {
        return _sessions.Count == 0
            ? 0
            : _sessions.Max(
                x => x.CommittedBytesPercent);
    }

    public double GetAverageCommitted()
    {
        return _sessions.Count == 0
            ? 0
            : Math.Round(
                _sessions.Average(
                    x => x.CommittedBytesPercent),
                2);
    }

    public double GetLowestAvailableMB()
    {
        return _sessions.Count == 0
            ? 0
            : _sessions.Min(
                x => x.AvailableMBytes);
    }

    public double GetPeakCacheFault()
    {
        return _sessions.Count == 0
            ? 0
            : _sessions.Max(
                x => x.CacheFaultsPerSec);
    }

    public void Clear()
    {
        _sessions.Clear();
    }

    public int GetCount()
    {
        return _sessions.Count;
    }
}