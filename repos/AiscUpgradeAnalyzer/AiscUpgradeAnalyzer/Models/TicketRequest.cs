namespace AiscUpgradeAnalyzer.Models;

public class TicketRequest
{
    public string TicketNo { get; set; } = "";

    public string EmployeeId { get; set; } = "";

    public string EmployeeName { get; set; } = "";

    public string ComId { get; set; } = "";

    public string Reason { get; set; } = "";

    public int CurrentRamGB { get; set; }

    public int RequestedRamGB { get; set; }
}