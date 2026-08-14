using AiscUpgradeAnalyzer.Models;

namespace AiscUpgradeAnalyzer.Services;

public class ApprovalDecisionService
{
    public ApprovalResult Analyze(
        TicketRequest request,
        string workload)
    {
        var result = new ApprovalResult();

        var standardService =
            new HardwareStandardService();

        var hardwareService =
            new HardwareCollectorService();

        var standard =
            standardService.GetStandard(
                workload);

        var hardware =
            hardwareService.Collect();

        result.Workload = workload;

        result.ActualRamGB =
            hardware.InstalledRamGB;

        result.CurrentRamGB =
            hardware.InstalledRamGB;

        result.StandardRamGB =
            standard.StandardRamGB;

        result.GapRamGB =
            result.StandardRamGB -
            result.CurrentRamGB;

        result.StandardSsdGB =
            standard.StandardSsdGB;

        result.ActualSsdGB =
            hardware.SystemDriveSizeGB;

        result.SsdGapGB =
            result.StandardSsdGB -
            result.ActualSsdGB;

        switch (workload)
        {
            case "Automation Tester":
                result.Decision = "APPROVE";
                result.Priority = "HIGH";
                result.Score = 80;
                break;

            case "Developer":
                result.Decision = "APPROVE";
                result.Priority = "MEDIUM";
                result.Score = 70;
                break;

            case "Power BI":
                result.Decision = "APPROVE";
                result.Priority = "MEDIUM";
                result.Score = 70;
                break;

            case "Data Analyst":
                result.Decision = "APPROVE";
                result.Priority = "MEDIUM";
                result.Score = 70;
                break;

            case "Video Editor":
                result.Decision = "APPROVE";
                result.Priority = "HIGH";
                result.Score = 90;
                break;

            default:
                result.Decision = "REVIEW";
                result.Priority = "LOW";
                result.Score = 20;
                break;
        }

        int targetRam =
            request.RequestedRamGB > 0
                ? request.RequestedRamGB
                : standard.StandardRamGB;

        result.Summary =
            $"มาตรฐาน RAM สำหรับ {workload} คือ {standard.StandardRamGB} GB";

        result.RecommendedUpgrade =
            $"RAM {result.CurrentRamGB} GB -> {targetRam} GB";

        result.RamStatus =
            result.ActualRamGB >=
            result.StandardRamGB
                ? "PASS"
                : "FAIL";

        result.CpuStatus =
            hardware.CpuCores >= 4
                ? "PASS"
                : "FAIL";

        result.SsdStatus =
            result.ActualSsdGB >=
            result.StandardSsdGB
                ? "PASS"
                : "FAIL";

        int healthScore = 0;

        if (result.RamStatus == "PASS")
            healthScore += 40;

        if (result.CpuStatus == "PASS")
            healthScore += 30;

        if (result.SsdStatus == "PASS")
            healthScore += 30;

        result.HardwareHealthScore =
            healthScore;

        if (healthScore >= 90)
        {
            result.OverallCompliance =
                "COMPLIANT";
        }
        else if (healthScore >= 60)
        {
            result.OverallCompliance =
                "PARTIALLY COMPLIANT";
        }
        else
        {
            result.OverallCompliance =
                "NON-COMPLIANT";
        }

        if (result.RamStatus == "PASS" &&
            result.CpuStatus == "PASS" &&
            result.SsdStatus == "PASS")
        {
            result.RecommendationText =
                "Current hardware meets corporate standard. No upgrade required.";
        }
        else
        {
            var recommendations =
                new List<string>();

            if (result.RamStatus == "FAIL")
            {
                recommendations.Add(
                    $"Upgrade RAM to {result.StandardRamGB} GB");
            }

            if (result.SsdStatus == "FAIL")
            {
                recommendations.Add(
                    $"Upgrade SSD to {result.StandardSsdGB} GB");
            }

            if (result.CpuStatus == "FAIL")
            {
                recommendations.Add(
                    "Upgrade CPU to minimum 4 cores");
            }

            result.RecommendationText =
                string.Join(
                    Environment.NewLine,
                    recommendations);
        }

        result.BusinessReasons.Add(
            $"Detected RAM : {result.ActualRamGB} GB");

        result.BusinessReasons.Add(
            $"Requested RAM : {request.RequestedRamGB} GB");

        result.BusinessReasons.Add(
            $"Standard RAM : {result.StandardRamGB} GB");

        result.BusinessReasons.Add(
            $"RAM Gap : {result.GapRamGB} GB");

        result.BusinessReasons.Add(
            $"Actual SSD : {result.ActualSsdGB} GB");

        result.BusinessReasons.Add(
            $"Standard SSD : {result.StandardSsdGB} GB");

        result.BusinessReasons.Add(
            $"SSD Gap : {result.SsdGapGB} GB");

        result.Evidence.Add(
            "Hardware Standard Matrix Evaluation");

        result.Evidence.Add(
            $"Detected RAM {result.ActualRamGB} GB");

        result.Evidence.Add(
            $"Detected CPU Cores {hardware.CpuCores}");

        result.Evidence.Add(
            $"Detected SSD {result.ActualSsdGB} GB");

        return result;
    }
}