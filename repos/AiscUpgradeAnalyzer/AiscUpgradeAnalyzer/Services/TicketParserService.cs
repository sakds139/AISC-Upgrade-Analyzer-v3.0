using System.Text.RegularExpressions;
using AiscUpgradeAnalyzer.Models;

namespace AiscUpgradeAnalyzer.Services;

public class TicketParserService
{
    public TicketRequest Parse(string text)
    {
        return new TicketRequest
        {
            TicketNo = Find(text, @"SD\d+"),

            EmployeeId = Find(
                text,
                @"รหัสพนักงาน\s*(\d+)"),

            EmployeeName = Find(
                text,
                @"ชื่อ-นามสกุล\s*(.*?)\s*บริษัท"),

            ComId = Find(
                text,
                @"ComID\s*([A-Z0-9]+)"),

            CurrentRamGB = ExtractCurrentRam(text),

            RequestedRamGB = ExtractRequestedRam(text),

            Reason = text
        };
    }

    private static string Find(
        string text,
        string pattern)
    {
        var match =
            Regex.Match(
                text,
                pattern,
                RegexOptions.IgnoreCase);

        if (!match.Success)
            return "";

        return match.Groups.Count > 1
            ? match.Groups[1].Value.Trim()
            : match.Value.Trim();
    }

    private static int ExtractCurrentRam(
        string text)
    {
        var match =
            Regex.Match(
                text,
                @"RAM\s*(\d+)\s*GB",
                RegexOptions.IgnoreCase);

        if (match.Success)
        {
            return int.Parse(
                match.Groups[1].Value);
        }

        return 16;
    }

    private static int ExtractRequestedRam(
        string text)
    {
        var match =
            Regex.Match(
                text,
                @"(\d+)\s*GB\s*.*?(?:เพิ่มเป็น|to)\s*(\d+)\s*GB",
                RegexOptions.IgnoreCase);

        if (match.Success)
        {
            return int.Parse(
                match.Groups[2].Value);
        }

        return 0;
    }
}