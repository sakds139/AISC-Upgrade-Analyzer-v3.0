using System.Diagnostics;
using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class PerformanceMonitorService
{
    public PerformanceEvidence Collect()
    {
        var result =
            new PerformanceEvidence();

        try
        {
            using var committedCounter =
                new PerformanceCounter(
                    "Memory",
                    "% Committed Bytes In Use");

            using var availableCounter =
                new PerformanceCounter(
                    "Memory",
                    "Available MBytes");

            using var cacheCounter =
                new PerformanceCounter(
                    "Memory",
                    "Cache Faults/sec");

            committedCounter.NextValue();
            availableCounter.NextValue();
            cacheCounter.NextValue();

            Thread.Sleep(1000);

            result.CommittedBytesPercent =
                Math.Round(
                    committedCounter.NextValue(),
                    2);

            result.AvailableMBytes =
                Math.Round(
                    availableCounter.NextValue(),
                    2);

            result.CacheFaultsPerSec =
                Math.Round(
                    cacheCounter.NextValue(),
                    2);

            result.CaptureTime =
                DateTime.Now;
        }
        catch
        {
        }

        return result;
    }
}