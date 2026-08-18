namespace AiscEvidenceCollector.Models;

public class PerformanceSessionSnapshot
{
    public DateTime CaptureTime { get; set; }

    public double CommittedBytesPercent { get; set; }

    public double AvailableMBytes { get; set; }

    public double CacheFaultsPerSec { get; set; }
}
