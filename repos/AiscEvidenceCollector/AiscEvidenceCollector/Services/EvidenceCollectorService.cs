using System.Diagnostics;
using AiscEvidenceCollector.Models;
using Microsoft.VisualBasic.Devices;

namespace AiscEvidenceCollector.Services;

public class EvidenceCollectorService
{
    public ResourceEvidence Collect()
    {
        var result =
            new ResourceEvidence();

        var computer =
            new ComputerInfo();

        double totalRamGb =
            computer.TotalPhysicalMemory /
            1024d /
            1024d /
            1024d;

        double availableRamGb =
            computer.AvailablePhysicalMemory /
            1024d /
            1024d /
            1024d;

        double usedRamGb =
            totalRamGb -
            availableRamGb;

        result.MemoryUsagePercent =
            Math.Round(
                usedRamGb /
                totalRamGb * 100,
                2);

        result.AvailableMemoryGB =
            Math.Round(
                availableRamGb,
                2);

        result.CpuUsagePercent =
            0;

        Process? topProcess = null;

        long highestMemory = 0;

        foreach (var process in
                 Process.GetProcesses())
        {
            try
            {
                if (process.WorkingSet64 >
                    highestMemory)
                {
                    highestMemory =
                        process.WorkingSet64;

                    topProcess =
                        process;
                }
            }
            catch
            {
            }
        }

        if (topProcess != null)
        {
            result.TopProcess =
                topProcess.ProcessName;

            result.TopProcessMemoryGB =
                Math.Round(
                    highestMemory /
                    1024d /
                    1024d /
                    1024d,
                    2);
        }

        result.CaptureTime =
            DateTime.Now;

        return result;
    }
}