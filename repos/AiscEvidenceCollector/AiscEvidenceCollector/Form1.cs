using AiscEvidenceCollector.Models;
using AiscEvidenceCollector.Services;

namespace AiscEvidenceCollector;

public partial class Form1 : Form
{
    private void btnGenerateReport_Click(
        object sender,
        EventArgs e)
    {
        var device =
            new DeviceIdentityService()
                .Collect();

        var workloadAnalyzer =
            new WorkloadAnalyzerService();

        var processAnalyzer =
            new ProcessAnalyzerService();

        var workload =
            workloadAnalyzer.Analyze(
                processAnalyzer
                    .GetTop10Processes()
                    .Select(
                        x => x.ProcessName));

        var assessmentService =
            new AssessmentEngineService();

        var assessment =
            assessmentService.Analyze(
                _captureService,
                workload);

        txtResult.Text =
            ThaiReportGeneratorService.Generate(
                device,
                assessment,
                _captureService,
                _performanceSessionService);
    }
    private readonly CaptureSessionService
        _captureService = new();

    private readonly PerformanceSessionService
        _performanceSessionService = new();
    private readonly ProcessTrackingService
        _processTrackingService = new();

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

        _performanceSessionService.Clear();
        _processTrackingService.Clear(); 

        _captureTimer?.Start();

        txtResult.Text =
            "=== CAPTURE STARTED ===" +
            Environment.NewLine +
            Environment.NewLine +

            $"Start Time : {DateTime.Now}" +
            Environment.NewLine +

            "Collecting Evidence..." +
            Environment.NewLine +

            "Task Manager + Performance Monitor";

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

        var workloadAnalyzer =
    new WorkloadAnalyzerService();

        var processAnalyzer =
            new ProcessAnalyzerService();

        var workload =
            workloadAnalyzer.Analyze(
                processAnalyzer
                    .GetTop10Processes()
                    .Select(
                        x => x.ProcessName));

        var assessment =
            assessmentService.Analyze(
                _captureService,
                workload);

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

            "=== PERFORMANCE SUMMARY ===" +
            Environment.NewLine +

            $"Peak Committed Bytes : {_performanceSessionService.GetPeakCommitted()} %" +
            Environment.NewLine +

            $"Average Committed Bytes : {_performanceSessionService.GetAverageCommitted()} %" +
            Environment.NewLine +

            $"Lowest Available MB : {_performanceSessionService.GetLowestAvailableMB()}" +
            Environment.NewLine +

            $"Peak Cache Faults : {_performanceSessionService.GetPeakCacheFault()}" +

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

        var performanceService =
            new PerformanceMonitorService();

        var processAnalyzer =
            new ProcessAnalyzerService();

        var workloadAnalyzer =
            new WorkloadAnalyzerService();

        var evidence =
            evidenceService.Collect();

        var perf =
            performanceService.Collect();

        var topProcesses =
            processAnalyzer.GetTop10Processes();
        _processTrackingService.Update(
    topProcesses);

        var peakProcesses =
            _processTrackingService
                .GetPeakProcesses(
                    topProcesses);

        var workload =
            workloadAnalyzer.Analyze(
                topProcesses.Select(
                    x => x.ProcessName));

        _captureService.AddSample(
            evidence);

        _performanceSessionService.Add(
            new PerformanceSessionSnapshot
            {
                CaptureTime =
                    perf.CaptureTime,

                CommittedBytesPercent =
                    perf.CommittedBytesPercent,

                AvailableMBytes =
                    perf.AvailableMBytes,

                CacheFaultsPerSec =
                    perf.CacheFaultsPerSec
            });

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

            "=== PERFORMANCE MONITOR ===" +
            Environment.NewLine +

            $"Committed Bytes : {perf.CommittedBytesPercent} %" +
            Environment.NewLine +

            $"Available MBytes : {perf.AvailableMBytes}" +
            Environment.NewLine +

            $"Cache Faults/sec : {perf.CacheFaultsPerSec}" +

            Environment.NewLine +
            Environment.NewLine +

            $"Current RAM Usage : {evidence.MemoryUsagePercent} %" +
            Environment.NewLine +

            $"Current Available RAM : {evidence.AvailableMemoryGB} GB" +
            Environment.NewLine +

            $"Top Process : {evidence.TopProcess}" +
            Environment.NewLine +

            $"Process Memory : {evidence.TopProcessMemoryGB} GB" +

            Environment.NewLine +
            Environment.NewLine +

            "=== WORKLOAD ANALYSIS ===" +
            Environment.NewLine +

            $"Detected Workload : {workload}";

        txtResult.Text +=
            Environment.NewLine +
            Environment.NewLine +

            "=== TOP MEMORY CONSUMERS ===" +
            Environment.NewLine;

        foreach (var process
    in peakProcesses)
        {
            txtResult.Text +=
                $"{process.ProcessName}" +
                Environment.NewLine +

                $"   Current : " +
                $"{process.CurrentMemoryGB} GB" +
                Environment.NewLine +

                $"   Peak    : " +
                $"{process.PeakMemoryGB} GB" +
                Environment.NewLine +
                Environment.NewLine;
        }
    }
}