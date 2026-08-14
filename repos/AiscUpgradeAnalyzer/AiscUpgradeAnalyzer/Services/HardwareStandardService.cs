using AiscUpgradeAnalyzer.Models;

namespace AiscUpgradeAnalyzer.Services;

public class HardwareStandardService
{
    private readonly List<HardwareStandard> _standards =
    [
        new()
        {
            Workload = "Office",
            StandardRamGB = 16,
            StandardSsdGB = 256
        },

        new()
        {
            Workload = "Developer",
            StandardRamGB = 32,
            StandardSsdGB = 512
        },

        new()
        {
            Workload = "Automation Tester",
            StandardRamGB = 32,
            StandardSsdGB = 512
        },

        new()
        {
            Workload = "Power BI",
            StandardRamGB = 32,
            StandardSsdGB = 512
        },

        new()
        {
            Workload = "Data Analyst",
            StandardRamGB = 32,
            StandardSsdGB = 512
        },

        new()
        {
            Workload = "Video Editor",
            StandardRamGB = 64,
            StandardSsdGB = 1000
        }
    ];

    public HardwareStandard GetStandard(
        string workload)
    {
        return _standards.FirstOrDefault(
                   x => x.Workload == workload)
               ??
               _standards.First(
                   x => x.Workload == "Office");
    }
}