using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class AssessmentEngineService
{
    public AssessmentResult Analyze(
        CaptureSessionService session,
        string workloadType)
    {
        var result =
            new AssessmentResult();

        result.WorkloadType =
            workloadType;

        var workloadAnalyzer =
            new WorkloadAnalyzerService();

        result.WorkloadWeight =
            workloadAnalyzer.GetWeight(
                workloadType);

        result.PeakRamPercent =
            session.GetPeakMemory();

        result.AverageRamPercent =
            session.GetAverageMemory();

        result.LowestAvailableRamGB =
            session.GetLowestAvailableRam();

        int score = 0;

        if (result.PeakRamPercent >= 70)
        {
            score += 20;

            result.Findings.Add(
                "RAM utilization exceeded 70%.");
        }

        if (result.PeakRamPercent >= 85)
        {
            score += 40;

            result.Findings.Add(
                "Peak RAM usage exceeded 85%.");
        }

        if (result.LowestAvailableRamGB <= 4)
        {
            score += 20;

            result.Findings.Add(
                "Available RAM dropped below 4 GB.");
        }

        if (result.LowestAvailableRamGB <= 2)
        {
            score += 40;

            result.Findings.Add(
                "Available RAM dropped below 2 GB.");
        }

        if (session.GetSampleCount() >= 3)
        {
            score += 10;

            result.Findings.Add(
                "Evidence collected from multiple samples.");
        }

        if (session.GetSampleCount() >= 10)
        {
            score += 10;

            result.Findings.Add(
                "Long running capture session detected.");
        }

        score += result.WorkloadWeight;

        result.MemoryPressureScore =
            Math.Min(
                score,
                100);

        result.Confidence =
            result.MemoryPressureScore;

        if (result.MemoryPressureScore >= 80)
        {
            result.Status =
                "CRITICAL";

            result.Decision =
                "APPROVE";

            result.Recommendation =
                "Upgrade RAM recommended.";
        }
        else if (result.MemoryPressureScore >= 50)
        {
            result.Status =
                "WARNING";

            result.Decision =
                "REVIEW";

            result.Recommendation =
                "Further investigation recommended.";
        }
        else
        {
            result.Status =
                "PASS";

            result.Decision =
                "NO UPGRADE REQUIRED";

            result.Recommendation =
                "Current hardware is sufficient.";
        }

        result.Summary =
            $"Workload Type : {result.WorkloadType}\r\n" +
            $"Workload Weight : {result.WorkloadWeight}\r\n\r\n" +

            $"Peak RAM Usage : {result.PeakRamPercent}%\r\n" +
            $"Average RAM Usage : {result.AverageRamPercent}%\r\n" +
            $"Lowest Available RAM : {result.LowestAvailableRamGB} GB\r\n\r\n" +

            $"Memory Pressure Score : {result.MemoryPressureScore}\r\n" +
            $"Confidence : {result.Confidence}%\r\n\r\n" +

            "Findings\r\n" +

            string.Join(
                "\r\n",
                result.Findings) +

            "\r\n\r\n" +

            $"Assessment Status : {result.Status}\r\n" +
            $"Decision : {result.Decision}\r\n" +
            $"Recommendation : {result.Recommendation}";

        return result;
    }
}