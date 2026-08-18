namespace AiscEvidenceCollector.Models;

public class ProcessCaptureSnapshot
{
    public DateTime CaptureTime { get; set; }

    public string ProcessName { get; set; } = "";

    public double MemoryGB { get; set; }

    public int Rank { get; set; }
}