namespace AiscUpgradeAnalyzer.Services;

public class WorkloadAnalyzerService
{
    public string Analyze(string text)
    {
        text = text.ToLower();

        if (text.Contains("regression"))
            return "Automation Tester";

        if (text.Contains("automation"))
            return "Automation Tester";

        if (text.Contains("skyfbb"))
            return "Automation Tester";

        if (text.Contains("power bi"))
            return "Power BI";

        if (text.Contains("powerbi"))
            return "Power BI";

        if (text.Contains("python"))
            return "Data Analyst";

        if (text.Contains("build"))
            return "Developer";

        if (text.Contains("vs code"))
            return "Developer";

        if (text.Contains("visual studio"))
            return "Developer";

        if (text.Contains("after effect"))
            return "Video Editor";

        return "Office";
    }
}