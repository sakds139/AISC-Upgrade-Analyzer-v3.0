using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class DeviceIdentityService
{
    public DeviceIdentity Collect()
    {
        var hardware =
            new HardwareCollectorService()
                .Collect();

        return new DeviceIdentity
        {
            ComputerName =
                Environment.MachineName,

            HostName =
                Environment.MachineName,

            UserName =
                Environment.UserName,

            DomainName =
                Environment.UserDomainName,

            FullUserName =
                $"{Environment.UserDomainName}\\{Environment.UserName}",

            CpuName =
                hardware.CpuName,

            InstalledRamGB =
                hardware.TotalRamGB
        };
    }
}