using System.Diagnostics;
using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class ProcessAnalyzerService
{
    public List<ProcessCaptureSnapshot> GetTop10Processes()
    {
        var result =
            new List<ProcessCaptureSnapshot>();

        try
        {
            var processes =
                Process.GetProcesses()
                .OrderByDescending(
                    p =>
                    {
                        try
                        {
                            return p.WorkingSet64;
                        }
                        catch
                        {
                            return 0;
                        }
                    })
                .Take(10)
                .ToList();

            for (int i = 0; i < processes.Count; i++)
            {
                try
                {
                    result.Add(
                        new ProcessCaptureSnapshot
                        {
                            Rank = i + 1,

                            ProcessName =
                                processes[i].ProcessName,

                            MemoryGB =
                                Math.Round(
                                    processes[i].WorkingSet64 /
                                    1024d /
                                    1024d /
                                    1024d,
                                    2),

                            CaptureTime =
                                DateTime.Now
                        });
                }
                catch
                {
                }
            }
        }
        catch
        {
        }

        return result;
    }
}