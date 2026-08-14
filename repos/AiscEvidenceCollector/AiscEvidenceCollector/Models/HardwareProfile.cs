namespace AiscEvidenceCollector.Models;

public class HardwareProfile
{
    public string ComputerName { get; set; } = "";

    public string CpuName { get; set; } = "";

    public int CpuCore { get; set; }

    public int TotalRamGB { get; set; }

    public double DiskSizeGB { get; set; }

    public double FreeDiskGB { get; set; }

    public string WindowsVersion { get; set; } = "";
}