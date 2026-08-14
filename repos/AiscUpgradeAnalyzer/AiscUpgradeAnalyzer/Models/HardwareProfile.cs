namespace AiscUpgradeAnalyzer.Models;

public class HardwareProfile
{
    public string ComputerName { get; set; } = "";

    public string OperatingSystem { get; set; } = "";

    public string CpuName { get; set; } = "";

    public int CpuCores { get; set; }

    public int InstalledRamGB { get; set; }

    public double SystemDriveSizeGB { get; set; }

    public double SystemDriveFreeGB { get; set; }

    public bool IsSsdDetected { get; set; }
}