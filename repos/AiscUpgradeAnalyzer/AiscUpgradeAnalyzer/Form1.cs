using System.Text;
using AiscUpgradeAnalyzer.Services;

namespace AiscUpgradeAnalyzer;

public partial class Form1 : Form
{
    private string _latestReport = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void btnAnalyze_Click(object sender, EventArgs e)
    {
        try
        {
            var parser = new TicketParserService();

            var ticket =
                parser.Parse(txtTicket.Text);

            var workloadService =
                new WorkloadAnalyzerService();

            var workload =
                workloadService.Analyze(
                    ticket.Reason);

            var decisionService =
                new ApprovalDecisionService();

            var result =
                decisionService.Analyze(
                    ticket,
                    workload);

            lblDecision.Text =
                result.Decision;

            lblPriority.Text =
                result.Priority;

            lblScore.Text =
                result.HardwareHealthScore.ToString();

            lblWorkload.Text =
                result.Workload;

            var report =
                "======================================\r\n" +
                "AISC UPGRADE ANALYZER\r\n" +
                "======================================\r\n\r\n" +

                "Ticket\r\n" +
                ticket.TicketNo + "\r\n\r\n" +

                "Employee ID\r\n" +
                ticket.EmployeeId + "\r\n\r\n" +

                "Employee Name\r\n" +
                ticket.EmployeeName + "\r\n\r\n" +

                "ComID\r\n" +
                ticket.ComId + "\r\n\r\n" +

                "CURRENT RAM\r\n" +
                result.ActualRamGB +
                " GB\r\n\r\n" +

                "REQUESTED RAM\r\n" +
                ticket.RequestedRamGB +
                " GB\r\n\r\n" +

                "STANDARD RAM\r\n" +
                result.StandardRamGB +
                " GB\r\n\r\n" +

                "RAM GAP\r\n" +
                result.GapRamGB +
                " GB\r\n\r\n" +

                "STANDARD SSD\r\n" +
                result.StandardSsdGB +
                " GB\r\n\r\n" +

                "ACTUAL SSD\r\n" +
                result.ActualSsdGB +
                " GB\r\n\r\n" +

                "SSD GAP\r\n" +
                result.SsdGapGB +
                " GB\r\n\r\n" +

                "======================================\r\n\r\n" +

                "WORKLOAD\r\n" +
                result.Workload + "\r\n\r\n" +

                "DECISION\r\n" +
                result.Decision + "\r\n\r\n" +

                "PRIORITY\r\n" +
                result.Priority + "\r\n\r\n" +

                "SCORE\r\n" +
                result.Score + "\r\n\r\n" +

                "======================================\r\n\r\n" +

                "EXECUTIVE SUMMARY\r\n\r\n" +
                result.Summary + "\r\n\r\n" +

                "======================================\r\n\r\n" +

                "RECOMMENDED UPGRADE\r\n\r\n" +
                result.RecommendedUpgrade + "\r\n\r\n" +

                "======================================\r\n\r\n" +

                "BUSINESS JUSTIFICATION\r\n\r\n" +
                string.Join(
                    Environment.NewLine,
                    result.BusinessReasons) +

                "\r\n\r\n======================================\r\n\r\n" +

                "HARDWARE COMPLIANCE MATRIX\r\n\r\n" +

                "RAM : " +
                result.ActualRamGB +
                " GB / " +
                result.StandardRamGB +
                " GB = " +
                result.RamStatus +
                "\r\n" +

                "CPU : " +
                result.CpuStatus +
                "\r\n" +

                "SSD : " +
                result.ActualSsdGB +
                " GB / " +
                result.StandardSsdGB +
                " GB = " +
                result.SsdStatus +
                "\r\n\r\n" +

                "OVERALL STATUS\r\n" +
                result.OverallCompliance +

                "\r\n\r\n" +

                "HARDWARE HEALTH SCORE\r\n" +
                result.HardwareHealthScore +
                "/100" +

                "\r\n\r\n======================================\r\n\r\n" +

                "SMART RECOMMENDATION\r\n\r\n" +
                result.RecommendationText +

                "\r\n\r\n======================================\r\n\r\n" +

                "EVIDENCE\r\n\r\n" +
                string.Join(
                    Environment.NewLine,
                    result.Evidence);

            _latestReport = report;

            txtResult.Text = report;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Analyze Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnSaveReport_Click(
        object sender,
        EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(
                _latestReport))
            {
                MessageBox.Show(
                    "กรุณาวิเคราะห์ Ticket ก่อน");

                return;
            }

            using SaveFileDialog dialog =
                new SaveFileDialog();

            dialog.Filter =
                "Text Files (*.txt)|*.txt";

            dialog.FileName =
                "AISC_Report.txt";

            if (dialog.ShowDialog()
                == DialogResult.OK)
            {
                File.WriteAllText(
                    dialog.FileName,
                    _latestReport,
                    Encoding.UTF8);

                MessageBox.Show(
                    "บันทึกรายงานเรียบร้อยแล้ว");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message);
        }
    }

    private void btnExportHtml_Click(
        object sender,
        EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(
                _latestReport))
            {
                MessageBox.Show(
                    "กรุณาวิเคราะห์ Ticket ก่อน");

                return;
            }

            using SaveFileDialog dialog =
                new SaveFileDialog();

            dialog.Filter =
                "HTML Files (*.html)|*.html";

            dialog.FileName =
                "AISC_Report.html";

            if (dialog.ShowDialog()
                == DialogResult.OK)
            {
                string html =
                    "<!DOCTYPE html>" +
                    "<html>" +
                    "<head>" +
                    "<meta charset='utf-8'>" +
                    "<title>AISC Upgrade Assessment Report</title>" +
                    "<style>" +
                    "body{font-family:Segoe UI;padding:40px;background:#f5f7fa;}" +
                    ".report{background:white;padding:20px;border-radius:8px;box-shadow:0 0 10px #ccc;}" +
                    "h1{color:#005BAC;}" +
                    "pre{font-family:Consolas;white-space:pre-wrap;}" +
                    "</style>" +
                    "</head>" +
                    "<body>" +
                    "<h1>AISC Upgrade Assessment Report</h1>" +
                    "<div class='report'>" +
                    "<pre>" +
                    System.Net.WebUtility.HtmlEncode(
                        _latestReport) +
                    "</pre>" +
                    "</div>" +
                    "</body>" +
                    "</html>";

                File.WriteAllText(
                    dialog.FileName,
                    html,
                    Encoding.UTF8);

                MessageBox.Show(
                    "Export HTML สำเร็จ");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message);
        }
    }
}