namespace AiscEvidenceCollector
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblMachine;
        private Label lblRam;
        private Label lblCpu;
        private Label lblProcess;

        private Button btnCollectEvidence;
        private Button btnStartCapture;
        private Button btnStopCapture;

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
            lblMachine = new Label();
            lblRam = new Label();
            lblCpu = new Label();
            lblProcess = new Label();

            btnCollectEvidence = new Button();
            btnStartCapture = new Button();
            btnStopCapture = new Button();

            txtResult = new RichTextBox();

            SuspendLayout();

            // lblMachine

            lblMachine.AutoSize = true;
            lblMachine.Location = new Point(20, 20);
            lblMachine.Name = "lblMachine";
            lblMachine.Size = new Size(80, 15);
            lblMachine.Text = "Machine : -";

            // lblRam

            lblRam.AutoSize = true;
            lblRam.Location = new Point(20, 50);
            lblRam.Name = "lblRam";
            lblRam.Size = new Size(80, 15);
            lblRam.Text = "RAM : -";

            // lblCpu

            lblCpu.AutoSize = true;
            lblCpu.Location = new Point(20, 80);
            lblCpu.Name = "lblCpu";
            lblCpu.Size = new Size(80, 15);
            lblCpu.Text = "CPU : -";

            // lblProcess

            lblProcess.AutoSize = true;
            lblProcess.Location = new Point(20, 110);
            lblProcess.Name = "lblProcess";
            lblProcess.Size = new Size(120, 15);
            lblProcess.Text = "Top Process : -";

            // btnCollectEvidence

            btnCollectEvidence.Location =
                new Point(20, 150);

            btnCollectEvidence.Name =
                "btnCollectEvidence";

            btnCollectEvidence.Size =
                new Size(180, 40);

            btnCollectEvidence.Text =
                "Collect Evidence";

            btnCollectEvidence.UseVisualStyleBackColor =
                true;

            btnCollectEvidence.Click +=
                btnCollectEvidence_Click;

            // btnStartCapture

            btnStartCapture.Location =
                new Point(220, 150);

            btnStartCapture.Name =
                "btnStartCapture";

            btnStartCapture.Size =
                new Size(180, 40);

            btnStartCapture.Text =
                "Start Capture";

            btnStartCapture.UseVisualStyleBackColor =
                true;

            btnStartCapture.Click +=
                btnStartCapture_Click;

            // btnStopCapture

            btnStopCapture.Location =
                new Point(420, 150);

            btnStopCapture.Name =
                "btnStopCapture";

            btnStopCapture.Size =
                new Size(180, 40);

            btnStopCapture.Text =
                "Stop Capture";

            btnStopCapture.UseVisualStyleBackColor =
                true;

            btnStopCapture.Click +=
                btnStopCapture_Click;

            // txtResult

            txtResult.Location =
                new Point(20, 210);

            txtResult.Name =
                "txtResult";

            txtResult.Size =
                new Size(900, 320);

            txtResult.ReadOnly = true;

            txtResult.Font =
                new Font(
                    "Consolas",
                    10F);

            // Form

            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            ClientSize =
                new Size(950, 570);

            Controls.Add(lblMachine);
            Controls.Add(lblRam);
            Controls.Add(lblCpu);
            Controls.Add(lblProcess);

            Controls.Add(btnCollectEvidence);
            Controls.Add(btnStartCapture);
            Controls.Add(btnStopCapture);

            Controls.Add(txtResult);

            Name = "Form1";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "AISC Evidence Collector v3.0";

            ResumeLayout(false);

            PerformLayout();
        }
    }
}