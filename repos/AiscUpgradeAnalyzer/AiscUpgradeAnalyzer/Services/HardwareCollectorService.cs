using AiscUpgradeAnalyzer.Models;
using Microsoft.VisualBasic.Devices;

namespace AiscUpgradeAnalyzer.Services;

public class HardwareCollectorService
{
    public HardwareProfile Collect()
    {
        var profile =
            new HardwareProfile();

        profile.ComputerName =
            Environment.MachineName;

        profile.OperatingSystem =
            Environment.OSVersion.ToString();

        var computer =
            new ComputerInfo();

        profile.InstalledRamGB =
            (int)Math.Round(
                computer.TotalPhysicalMemory /
                1024d /
                1024d /
                1024d);

        profile.CpuName =
            Environment.GetEnvironmentVariable(
                "PROCESSOR_IDENTIFIER")
            ?? "Unknown CPU";

        profile.CpuCores =
            Environment.ProcessorCount;

        try
        {
            var drive =
                DriveInfo.GetDrives()
                .FirstOrDefault(
                    x => x.IsReady &&
                         x.Name.StartsWith("C"));

            if (drive != null)
            {
                profile.SystemDriveSizeGB =
                    Math.Round(
                        drive.TotalSize /
                        1024d /
                        1024d /
                        1024d,
                        1);

                profile.SystemDriveFreeGB =
                    Math.Round(
                        drive.AvailableFreeSpace /
                        1024d /
                        1024d /
                        1024d,
                        1);
            }
        }
        catch
        {
        }

        profile.IsSsdDetected =
            profile.SystemDriveSizeGB > 0;

        return profile;
    }

    public int GetInstalledRamGB()
    {
        return Collect().InstalledRamGB;
    }
}