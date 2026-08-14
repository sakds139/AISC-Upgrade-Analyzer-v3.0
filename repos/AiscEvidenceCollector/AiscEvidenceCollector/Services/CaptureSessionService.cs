using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class CaptureSessionService
{
    private readonly List<EvidenceSession>
        _sessions = new();

    public void AddSample(
        ResourceEvidence evidence)
    {
        _sessions.Add(
            new EvidenceSession
            {
                CaptureTime =
                    evidence.CaptureTime,

                MemoryUsagePercent =
                    evidence.MemoryUsagePercent,

                AvailableMemoryGB =
                    evidence.AvailableMemoryGB,

                TopProcess =
                    evidence.TopProcess,

                TopProcessMemoryGB =
                    evidence.TopProcessMemoryGB
            });
    }

    public List<EvidenceSession> GetAll()
    {
        return _sessions;
    }

    public void Clear()
    {
        _sessions.Clear();
    }

    public double GetPeakMemory()
    {
        return _sessions.Count == 0
            ? 0
            : _sessions.Max(
                x => x.MemoryUsagePercent);
    }

    public double GetAverageMemory()
    {
        return _sessions.Count == 0
            ? 0
            : Math.Round(
                _sessions.Average(
                    x => x.MemoryUsagePercent),
                2);
    }

    public double GetLowestAvailableRam()
    {
        return _sessions.Count == 0
            ? 0
            : _sessions.Min(
                x => x.AvailableMemoryGB);
    }

    public int GetSampleCount()
    {
        return _sessions.Count;
    }
}
