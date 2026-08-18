namespace AiscEvidenceCollector
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;

        private Label lblMachine;
        private Label lblRam;
        private Label lblCpu;
        private Label lblProcess;

        private Button btnCollectEvidence;
        private Button btnStartCapture;
        private Button btnStopCapture;
        private Button btnGenerateReport;

        private RichTextBox txtResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();

            lblMachine = new Label();
            lblRam = new Label();
            lblCpu = new Label();
            lblProcess = new Label();

            btnCollectEvidence = new Button();
            btnStartCapture = new Button();
            btnStopCapture = new Button();
            btnGenerateReport = new Button();

            txtResult = new RichTextBox();

            SuspendLayout();

            // ====================================================
            // FORM
            // ====================================================

            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackColor =
                Color.FromArgb(
                    30,
                    30,
                    30);

            ClientSize =
                new Size(
                    1300,
                    800);

            Font =
                new Font(
                    "Segoe UI",
                    9F);

            ForeColor =
                Color.White;

            Name =
                "Form1";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "AISC Evidence Platform";

            // ====================================================
            // TITLE
            // ====================================================

            lblTitle.AutoSize = true;

            lblTitle.Font =
                new Font(
                    "Segoe UI",
                    18F,
                    FontStyle.Bold);

            lblTitle.ForeColor =
                Color.DeepSkyBlue;

            lblTitle.Location =
                new Point(
                    20,
                    15);

            lblTitle.Text =
                "AISC Evidence Platform";

            // ====================================================
            // MACHINE
            // ====================================================

            lblMachine.AutoSize = true;

            lblMachine.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblMachine.Location =
                new Point(
                    20,
                    70);

            lblMachine.Text =
                "Machine : -";

            // ====================================================
            // RAM
            // ====================================================

            lblRam.AutoSize = true;

            lblRam.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblRam.Location =
                new Point(
                    20,
                    100);

            lblRam.Text =
                "RAM : -";

            // ====================================================
            // CPU
            // ====================================================

            lblCpu.AutoSize = true;

            lblCpu.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblCpu.Location =
                new Point(
                    20,
                    130);

            lblCpu.Text =
                "CPU : -";

            // ====================================================
            // PROCESS
            // ====================================================

            lblProcess.AutoSize = true;

            lblProcess.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblProcess.Location =
                new Point(
                    20,
                    160);

            lblProcess.Text =
                "Top Process : -";

            // ====================================================
            // BUTTON
            // Collect Evidence
            // ====================================================

            btnCollectEvidence.Location =
                new Point(
                    20,
                    210);

            btnCollectEvidence.Size =
                new Size(
                    180,
                    45);

            btnCollectEvidence.BackColor =
                Color.FromArgb(
                    0,
                    120,
                    212);

            btnCollectEvidence.ForeColor =
                Color.White;

            btnCollectEvidence.FlatStyle =
                FlatStyle.Flat;

            btnCollectEvidence.Text =
                "Collect Evidence";

            btnCollectEvidence.Click +=
                btnCollectEvidence_Click;

            // ====================================================
            // BUTTON
            // Start Capture
            // ====================================================

            btnStartCapture.Location =
                new Point(
                    220,
                    210);

            btnStartCapture.Size =
                new Size(
                    180,
                    45);

            btnStartCapture.BackColor =
                Color.FromArgb(
                    16,
                    124,
                    16);

            btnStartCapture.ForeColor =
                Color.White;

            btnStartCapture.FlatStyle =
                FlatStyle.Flat;

            btnStartCapture.Text =
                "Start Capture";

            btnStartCapture.Click +=
                btnStartCapture_Click;

            // ====================================================
            // BUTTON
            // Stop Capture
            // ====================================================

            btnStopCapture.Location =
                new Point(
                    420,
                    210);

            btnStopCapture.Size =
                new Size(
                    180,
                    45);

            btnStopCapture.BackColor =
                Color.FromArgb(
                    209,
                    52,
                    56);

            btnStopCapture.ForeColor =
                Color.White;

            btnStopCapture.FlatStyle =
                FlatStyle.Flat;

            btnStopCapture.Text =
                "Stop Capture";

            btnStopCapture.Click +=
                btnStopCapture_Click;

            // ====================================================
            // BUTTON
            // Generate Report
            // ====================================================

            btnGenerateReport.Location =
                new Point(
                    620,
                    210);

            btnGenerateReport.Size =
                new Size(
                    220,
                    45);

            btnGenerateReport.BackColor =
                Color.FromArgb(
                    255,
                    185,
                    0);

            btnGenerateReport.ForeColor =
                Color.Black;

            btnGenerateReport.FlatStyle =
                FlatStyle.Flat;

            btnGenerateReport.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            btnGenerateReport.Text =
                "Generate Thai Report";

            btnGenerateReport.Click +=
                btnGenerateReport_Click;

            // ====================================================
            // RESULT BOX
            // ====================================================

            txtResult.Location =
                new Point(
                    20,
                    290);

            txtResult.Size =
                new Size(
                    1240,
                    470);

            txtResult.BackColor =
                Color.FromArgb(
                    37,
                    37,
                    38);

            txtResult.ForeColor =
                Color.White;

            txtResult.BorderStyle =
                BorderStyle.FixedSingle;

            txtResult.ReadOnly = true;

            txtResult.Font =
                new Font(
                    "Consolas",
                    10F);

            // ====================================================
            // ADD CONTROLS
            // ====================================================

            Controls.Add(lblTitle);

            Controls.Add(lblMachine);
            Controls.Add(lblRam);
            Controls.Add(lblCpu);
            Controls.Add(lblProcess);

            Controls.Add(btnCollectEvidence);
            Controls.Add(btnStartCapture);
            Controls.Add(btnStopCapture);
            Controls.Add(btnGenerateReport);

            Controls.Add(txtResult);

            ResumeLayout(false);
            PerformLayout();
        }
    }
} 