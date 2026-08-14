using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public class AssessmentEngineService
{
    public AssessmentResult Analyze(
        CaptureSessionService session)
    {
        var result =
            new AssessmentResult();

        result.PeakRamPercent =
            session.GetPeakMemory();

        result.AverageRamPercent =
            session.GetAverageMemory();

        result.LowestAvailableRamGB =
            session.GetLowestAvailableRam();

        int confidence = 0;

        // ----------------------
        // RAM Usage Analysis
        // ----------------------

        if (result.PeakRamPercent >= 70)
        {
            result.Findings.Add(
                "RAM utilization exceeded 70%.");

            confidence += 20;
        }

        if (result.PeakRamPercent >= 85)
        {
            result.Findings.Add(
                "Peak RAM usage exceeded 85%.");

            confidence += 40;
        }

        if (result.PeakRamPercent >= 95)
        {
            result.Findings.Add(
                "Peak RAM usage exceeded 95%.");

            confidence += 20;
        }

        // ----------------------
        // Available RAM Analysis
        // ----------------------

        if (result.LowestAvailableRamGB <= 4)
        {
            result.Findings.Add(
                "Available RAM dropped below 4 GB.");

            confidence += 20;
        }

        if (result.LowestAvailableRamGB <= 2)
        {
            result.Findings.Add(
                "Available RAM dropped below 2 GB.");

            confidence += 40;
        }

        // ----------------------
        // Sample Count Analysis
        // ----------------------

        if (session.GetSampleCount() >= 3)
        {
            result.Findings.Add(
                "Evidence collected from multiple samples.");

            confidence += 10;
        }

        if (session.GetSampleCount() >= 10)
        {
            result.Findings.Add(
                "Long running capture session detected.");

            confidence += 10;
        }

        result.Confidence =
            Math.Min(
                confidence,
                100);

        // ----------------------
        // Decision Logic
        // ----------------------

        if (result.Confidence >= 80)
        {
            result.Status =
                "CRITICAL";

            result.Decision =
                "APPROVE";

            result.Recommendation =
                "Upgrade RAM recommended.";
        }
        else if (result.Confidence >= 50)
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
            $"Peak RAM Usage : {result.PeakRamPercent}%\r\n" +
            $"Average RAM Usage : {result.AverageRamPercent}%\r\n" +
            $"Lowest Available RAM : {result.LowestAvailableRamGB} GB\r\n" +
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