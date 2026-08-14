namespace AiscUpgradeAnalyzer.Models;

public class ApprovalResult
{
    public string Decision { get; set; } = "";

    public string Priority { get; set; } = "";

    public string Workload { get; set; } = "";

    public int Score { get; set; }

    public int HardwareHealthScore { get; set; }

    public string Summary { get; set; } = "";

    public string RecommendedUpgrade { get; set; } = "";

    public string RecommendationText { get; set; } = "";

    public int CurrentRamGB { get; set; }

    public int StandardRamGB { get; set; }

    public int GapRamGB { get; set; }

    public int ActualRamGB { get; set; }

    public string RamStatus { get; set; } = "";

    public string CpuStatus { get; set; } = "";

    public string SsdStatus { get; set; } = "";

    public string OverallCompliance { get; set; } = "";

    public int StandardSsdGB { get; set; }

    public double ActualSsdGB { get; set; }

    public double SsdGapGB { get; set; }

    public List<string> Evidence { get; set; }
        = new();

    public List<string> BusinessReasons { get; set; }
        = new();
}