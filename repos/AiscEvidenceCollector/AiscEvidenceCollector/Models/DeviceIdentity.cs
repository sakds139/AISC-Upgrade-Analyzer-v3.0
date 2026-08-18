namespace AiscEvidenceCollector.Models;

public class DeviceIdentity
{
    public string ComputerName { get; set; } = "";

    public string HostName { get; set; } = "";

    public string UserName { get; set; } = "";

    public string DomainName { get; set; } = "";

    public string FullUserName { get; set; } = "";

    public string CpuName { get; set; } = "";

    public double InstalledRamGB { get; set; }
}