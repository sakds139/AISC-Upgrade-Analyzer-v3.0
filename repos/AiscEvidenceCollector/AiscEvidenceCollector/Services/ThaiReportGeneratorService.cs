using System.Text;
using AiscEvidenceCollector.Models;

namespace AiscEvidenceCollector.Services;

public static class ThaiReportGeneratorService
{
    public static string Generate(
        DeviceIdentity device,
        AssessmentResult assessment,
        CaptureSessionService captureSession,
        PerformanceSessionService performanceSession)
    {
        var sb =
            new StringBuilder();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine(
            "AISC MEMORY ANALYSIS REPORT");

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            $"วันที่ : {DateTime.Now}");

        sb.AppendLine();

        sb.AppendLine(
            "ข้อมูลเครื่อง");

        sb.AppendLine();

        sb.AppendLine(
            $"Hostname : {device.HostName}");

        sb.AppendLine(
            $"Computer Name : {device.ComputerName}");

        sb.AppendLine(
            $"User Login : {device.FullUserName}");

        sb.AppendLine(
            $"CPU : {device.CpuName}");

        sb.AppendLine(
            $"RAM Installed : {device.InstalledRamGB} GB");

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            "ข้อมูลการวิเคราะห์");

        sb.AppendLine();

        sb.AppendLine(
            $"ประเภทผู้ใช้งาน : {assessment.WorkloadType}");

        sb.AppendLine(
            $"น้ำหนักลักษณะงาน : {assessment.WorkloadWeight}");

        sb.AppendLine(
            $"Memory Pressure Score : {assessment.MemoryPressureScore}");

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            "สรุปการใช้งานหน่วยความจำ");

        sb.AppendLine();

        sb.AppendLine(
            $"RAM สูงสุด : {captureSession.GetPeakMemory()} %");

        sb.AppendLine(
            $"RAM เฉลี่ย : {captureSession.GetAverageMemory()} %");

        sb.AppendLine(
            $"RAM ว่างต่ำสุด : {captureSession.GetLowestAvailableRam()} GB");

        sb.AppendLine();

        sb.AppendLine(
            $"Committed Bytes สูงสุด : {performanceSession.GetPeakCommitted()} %");

        sb.AppendLine(
            $"Committed Bytes เฉลี่ย : {performanceSession.GetAverageCommitted()} %");

        sb.AppendLine(
            $"Available Memory ต่ำสุด : {performanceSession.GetLowestAvailableMB()} MB");

        sb.AppendLine(
            $"Cache Faults สูงสุด : {performanceSession.GetPeakCacheFault()}");

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            "ผลการประเมิน");

        sb.AppendLine();

        sb.AppendLine(
            $"สถานะ : {assessment.Status}");

        sb.AppendLine(
            $"ผลการพิจารณา : {assessment.Decision}");

        sb.AppendLine(
            $"คำแนะนำ : {assessment.Recommendation}");

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            "ข้อค้นพบ");

        sb.AppendLine();

        foreach (var finding
            in assessment.Findings)
        {
            sb.AppendLine(
                $"- {finding}");
        }

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        sb.AppendLine();

        sb.AppendLine(
            "บทสรุปสำหรับผู้บริหาร");

        sb.AppendLine();

        if (assessment.Decision ==
            "NO UPGRADE REQUIRED")
        {
            sb.AppendLine(
                "จากข้อมูลที่เก็บรวบรวมในช่วงเวลาการวิเคราะห์");

            sb.AppendLine(
                "ไม่พบหลักฐานที่บ่งชี้ว่าหน่วยความจำ (RAM)");

            sb.AppendLine(
                "เป็นคอขวดของระบบในปัจจุบัน");

            sb.AppendLine(
                "จึงยังไม่แนะนำให้อัปเกรด RAM");
        }
        else
        {
            sb.AppendLine(
                "พบแนวโน้มการใช้งาน RAM ในระดับสูง");

            sb.AppendLine(
                "และเริ่มส่งผลต่อประสิทธิภาพการทำงาน");

            sb.AppendLine(
                "ควรพิจารณาเพิ่ม RAM");
        }

        sb.AppendLine();

        sb.AppendLine(
            "======================================================");

        return sb.ToString();
    }
}