namespace AiscEvidenceCollector.Models;

public class PerformanceEvidence
{
    public double CommittedBytesPercent { get; set; }

    public double AvailableMBytes { get; set; }

    public double CacheFaultsPerSec { get; set; }

    public DateTime CaptureTime { get; set; }
}