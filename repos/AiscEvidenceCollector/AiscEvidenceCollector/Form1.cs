using AiscEvidenceCollector.Services;

namespace AiscEvidenceCollector;

public partial class Form1 : Form
{
    private readonly CaptureSessionService
        _captureService = new();

    private System.Windows.Forms.Timer?
        _captureTimer;

    public Form1()
    {
        InitializeComponent();

        _captureTimer =
            new System.Windows.Forms.Timer();

        _captureTimer.Interval = 5000;

        _captureTimer.Tick +=
            CaptureTimer_Tick;
    }

    private void btnCollectEvidence_Click(
        object sender,
        EventArgs e)
    {
        var hardwareService =
            new HardwareCollectorService();

        var evidenceService =
            new EvidenceCollectorService();

        var hardware =
            hardwareService.Collect();

        var evidence =
            evidenceService.Collect();

        lblMachine.Text =
            $"Machine : {hardware.ComputerName}";

        lblRam.Text =
            $"RAM : {hardware.TotalRamGB} GB";

        lblCpu.Text =
            $"CPU : {hardware.CpuName}";

        lblProcess.Text =
            $"Top Process : {evidence.TopProcess}";

        txtResult.Text =
            "=== EVIDENCE SUMMARY ===" +
            Environment.NewLine +
            Environment.NewLine +

            $"Capture Time : {evidence.CaptureTime}" +
            Environment.NewLine +

            $"Memory Usage : {evidence.MemoryUsagePercent} %" +
            Environment.NewLine +

            $"Available RAM : {evidence.AvailableMemoryGB} GB" +
            Environment.NewLine +

            $"Top Process : {evidence.TopProcess}" +
            Environment.NewLine +

            $"Process Memory : {evidence.TopProcessMemoryGB} GB";
    }

    private void btnStartCapture_Click(
        object sender,
        EventArgs e)
    {
        _captureService.Clear();

        _captureTimer?.Start();

        txtResult.Text =
            "=== CAPTURE STARTED ===" +
            Environment.NewLine +
            Environment.NewLine +

            $"Start Time : {DateTime.Now}";

        MessageBox.Show(
            "Capture Started");
    }

    private void btnStopCapture_Click(
        object sender,
        EventArgs e)
    {
        _captureTimer?.Stop();

        var assessmentService =
            new AssessmentEngineService();

        var assessment =
            assessmentService.Analyze(
                _captureService);

        txtResult.Text +=
            Environment.NewLine +
            Environment.NewLine +

            "===================================" +
            Environment.NewLine +

            "FINAL SUMMARY" +

            Environment.NewLine +
            Environment.NewLine +

            $"Samples : {_captureService.GetSampleCount()}" +
            Environment.NewLine +

            $"Peak RAM : {_captureService.GetPeakMemory()} %" +
            Environment.NewLine +

            $"Average RAM : {_captureService.GetAverageMemory()} %" +
            Environment.NewLine +

            $"Lowest Available RAM : {_captureService.GetLowestAvailableRam()} GB" +

            Environment.NewLine +
            Environment.NewLine +

            "===================================" +
            Environment.NewLine +

            "ASSESSMENT RESULT" +

            Environment.NewLine +
            Environment.NewLine +

            assessment.Summary;

        MessageBox.Show(
            $"Status : {assessment.Status}" +
            Environment.NewLine +
            $"Decision : {assessment.Decision}");
    }

    private void CaptureTimer_Tick(
        object? sender,
        EventArgs e)
    {
        var evidenceService =
            new EvidenceCollectorService();

        var evidence =
            evidenceService.Collect();

        _captureService.AddSample(
            evidence);

        txtResult.Text =
            "=== CAPTURE SESSION ===" +
            Environment.NewLine +
            Environment.NewLine +

            $"Samples : {_captureService.GetSampleCount()}" +
            Environment.NewLine +

            $"Peak RAM : {_captureService.GetPeakMemory()} %" +
            Environment.NewLine +

            $"Average RAM : {_captureService.GetAverageMemory()} %" +
            Environment.NewLine +

            $"Lowest Available RAM : {_captureService.GetLowestAvailableRam()} GB" +
            Environment.NewLine +
            Environment.NewLine +

            $"Current RAM Usage : {evidence.MemoryUsagePercent} %" +
            Environment.NewLine +

            $"Current Available RAM : {evidence.AvailableMemoryGB} GB" +
            Environment.NewLine +

            $"Top Process : {evidence.TopProcess}" +
            Environment.NewLine +

            $"Process Memory : {evidence.TopProcessMemoryGB} GB";
    }
}