namespace AiscEvidenceCollector.Services;

public class WorkloadAnalyzerService
{
    public string Analyze(
        IEnumerable<string> processNames)
    {
        var joined =
            string.Join(
                " ",
                processNames)
            .ToLower();

        if (joined.Contains("pbidesktop"))
        {
            return "Power BI Analyst";
        }

        if (joined.Contains("excel"))
        {
            return "Data Analyst";
        }

        if (joined.Contains("devenv") ||
            joined.Contains("servicehub") ||
            joined.Contains("docker") ||
            joined.Contains("code"))
        {
            return "Software Developer";
        }

        if (joined.Contains("outlook") ||
            joined.Contains("teams"))
        {
            return "Office User";
        }

        return "General User";
    }

    public int GetWeight(
        string workload)
    {
        return workload switch
        {
            "Power BI Analyst" => 25,
            "Data Analyst" => 20,
            "Software Developer" => 15,
            "Office User" => 0,
            _ => 0
        };
    }
}