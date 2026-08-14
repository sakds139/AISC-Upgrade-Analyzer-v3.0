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
            lblRam.Size = new Size(55, 15);
            lblRam.Text = "RAM : -";

            // lblCpu

            lblCpu.AutoSize = true;
            lblCpu.Location = new Point(20, 80);
            lblCpu.Name = "lblCpu";
            lblCpu.Size = new Size(52, 15);
            lblCpu.Text = "CPU : -";

            // lblProcess

            lblProcess.AutoSize = true;
            lblProcess.Location = new Point(20, 110);
            lblProcess.Name = "lblProcess";
            lblProcess.Size = new Size(90, 15);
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

            // txtResult

            txtResult.Location =
                new Point(20, 210);

            txtResult.Name =
                "txtResult";

            txtResult.Size =
                new Size(740, 260);

            txtResult.ReadOnly =
                true;

            // Form1

            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            ClientSize =
                new Size(800, 500);

            Controls.Add(lblMachine);
            Controls.Add(lblRam);
            Controls.Add(lblCpu);
            Controls.Add(lblProcess);

            Controls.Add(btnCollectEvidence);

            Controls.Add(txtResult);

            Name = "Form1";

            Text =
                "AISC Evidence Collector v3.0";

            StartPosition =
                FormStartPosition.CenterScreen;

            ResumeLayout(false);

            PerformLayout();
        }
    }
}