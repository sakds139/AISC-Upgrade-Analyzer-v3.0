using AiscEvidenceCollector.Services;

namespace AiscEvidenceCollector;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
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

        MessageBox.Show(
            $"Machine : {hardware.ComputerName}\n" +
            $"RAM : {hardware.TotalRamGB} GB\n" +
            $"Memory Usage : {evidence.MemoryUsagePercent}%\n" +
            $"Available RAM : {evidence.AvailableMemoryGB} GB\n" +
            $"Top Process : {evidence.TopProcess}\n" +
            $"Process Memory : {evidence.TopProcessMemoryGB} GB");
    }
}
