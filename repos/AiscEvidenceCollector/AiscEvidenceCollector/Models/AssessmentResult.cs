namespace AiscEvidenceCollector.Models;

public class AssessmentResult
{
    public string Status { get; set; } = "";

    public string Decision { get; set; } = "";

    public string Recommendation { get; set; } = "";

    public string Summary { get; set; } = "";

    public string WorkloadType { get; set; } = "";

    public int WorkloadWeight { get; set; }

    public double PeakRamPercent { get; set; }

    public double AverageRamPercent { get; set; }

    public double LowestAvailableRamGB { get; set; }

    public int Confidence { get; set; }

    public int MemoryPressureScore { get; set; }

    public List<string> Findings { get; set; }
        = new();
}