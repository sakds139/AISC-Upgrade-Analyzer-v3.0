namespace AiscEvidenceCollector.Models;

public class ProcessPeakRecord
{
    public string ProcessName { get; set; } = "";

    public double CurrentMemoryGB { get; set; }

    public double PeakMemoryGB { get; set; }
}