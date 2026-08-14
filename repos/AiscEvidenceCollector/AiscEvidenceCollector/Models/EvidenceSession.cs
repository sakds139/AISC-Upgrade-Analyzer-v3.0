namespace AiscEvidenceCollector.Models;

public class EvidenceSession
{
    public DateTime CaptureTime { get; set; }

    public double MemoryUsagePercent { get; set; }

    public double AvailableMemoryGB { get; set; }

    public string TopProcess { get; set; } = "";

    public double TopProcessMemoryGB { get; set; }
}
