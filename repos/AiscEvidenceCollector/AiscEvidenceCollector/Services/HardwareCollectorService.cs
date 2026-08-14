using AiscEvidenceCollector.Models;
using Microsoft.VisualBasic.Devices;

namespace AiscEvidenceCollector.Services;

public class HardwareCollectorService
{
    public HardwareProfile Collect()
    {
        var profile =
            new HardwareProfile();

        profile.ComputerName =
            Environment.MachineName;

        profile.WindowsVersion =
            Environment.OSVersion.ToString();

        profile.CpuName =
            Environment.GetEnvironmentVariable(
                "PROCESSOR_IDENTIFIER")
            ?? "Unknown CPU";

        profile.CpuCore =
            Environment.ProcessorCount;

        var computer =
            new ComputerInfo();

        profile.TotalRamGB =
            (int)Math.Round(
                computer.TotalPhysicalMemory /
                1024d /
                1024d /
                1024d);

        try
        {
            var drive =
                DriveInfo.GetDrives()
                .FirstOrDefault(
                    x => x.IsReady &&
                         x.Name.StartsWith("C"));

            if (drive != null)
            {
                profile.DiskSizeGB =
                    Math.Round(
                        drive.TotalSize /
                        1024d /
                        1024d /
                        1024d,
                        1);

                profile.FreeDiskGB =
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

        return profile;
    }
}