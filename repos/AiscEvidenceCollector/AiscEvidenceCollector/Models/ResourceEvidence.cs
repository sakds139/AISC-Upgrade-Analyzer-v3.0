namespace AiscEvidenceCollector.Models;

public class ResourceEvidence
{
    public double MemoryUsagePercent { get; set; }

    public double CpuUsagePercent { get; set; }

    public double AvailableMemoryGB { get; set; }

    public string TopProcess { get; set; } = "";

    public double TopProcessMemoryGB { get; set; }

    public DateTime CaptureTime { get; set; }
}