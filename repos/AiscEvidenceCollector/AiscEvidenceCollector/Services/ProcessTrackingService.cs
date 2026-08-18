using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class ProcessTrackingService
{
    private readonly Dictionary<string, double>
        _peakMemory = new();

    public void Update(
        IEnumerable<ProcessCaptureSnapshot> processes)
    {
        foreach (var process in processes)
        {
            if (_peakMemory.ContainsKey(
                process.ProcessName))
            {
                if (process.MemoryGB >
                    _peakMemory[
                        process.ProcessName])
                {
                    _peakMemory[
                        process.ProcessName] =
                        process.MemoryGB;
                }
            }
            else
            {
                _peakMemory.Add(
                    process.ProcessName,
                    process.MemoryGB);
            }
        }
    }

    public List<ProcessPeakRecord>
        GetPeakProcesses(
            IEnumerable<ProcessCaptureSnapshot>
                currentProcesses)
    {
        var result =
            new List<ProcessPeakRecord>();

        foreach (var process
            in currentProcesses)
        {
            result.Add(
                new ProcessPeakRecord
                {
                    ProcessName =
                        process.ProcessName,

                    CurrentMemoryGB =
                        process.MemoryGB,

                    PeakMemoryGB =
                        _peakMemory.TryGetValue(
                            process.ProcessName,
                            out double value)
                            ? value
                            : process.MemoryGB
                });
        }

        return result
            .OrderByDescending(
                x => x.PeakMemoryGB)
            .ToList();
    }

    public void Clear()
    {
        _peakMemory.Clear();
    }
}