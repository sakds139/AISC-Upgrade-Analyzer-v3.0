namespace AiscUpgradeAnalyzer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubTitle;

        private Label lblTicket;

        private TextBox txtTicket;

        private RichTextBox txtResult;

        private Button btnAnalyze;
        private Button btnSaveReport;
        private Button btnExportHtml;

        private GroupBox grpSummary;

        private Label lblDecisionText;
        private Label lblPriorityText;
        private Label lblScoreText;
        private Label lblWorkloadText;

        private Label lblDecision;
        private Label lblPriority;
        private Label lblScore;
        private Label lblWorkload;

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
            pnlHeader = new Panel();

            lblTitle = new Label();
            lblSubTitle = new Label();

            lblTicket = new Label();

            txtTicket = new TextBox();

            txtResult = new RichTextBox();

            btnAnalyze = new Button();
            btnSaveReport = new Button();
            btnExportHtml = new Button();

            grpSummary = new GroupBox();

            lblDecisionText = new Label();
            lblPriorityText = new Label();
            lblScoreText = new Label();
            lblWorkloadText = new Label();

            lblDecision = new Label();
            lblPriority = new Label();
            lblScore = new Label();
            lblWorkload = new Label();

            SuspendLayout();

            // Header

            pnlHeader.BackColor =
                Color.FromArgb(0, 91, 172);

            pnlHeader.Dock =
                DockStyle.Top;

            pnlHeader.Height = 80;

            // Title

            lblTitle.Text =
                "AISC Upgrade Analyzer";

            lblTitle.ForeColor =
                Color.White;

            lblTitle.Font =
                new Font(
                    "Segoe UI",
                    20F,
                    FontStyle.Bold);

            lblTitle.Location =
                new Point(20, 10);

            lblTitle.AutoSize = true;

            // Subtitle

            lblSubTitle.Text =
                "Enterprise Hardware Assessment Platform";

            lblSubTitle.ForeColor =
                Color.White;

            lblSubTitle.Location =
                new Point(22, 50);

            lblSubTitle.AutoSize = true;

            pnlHeader.Controls.Add(
                lblTitle);

            pnlHeader.Controls.Add(
                lblSubTitle);

            // Ticket Label

            lblTicket.Text =
                "Ticket Information";

            lblTicket.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblTicket.Location =
                new Point(20, 100);

            lblTicket.AutoSize = true;

            // Ticket Input

            txtTicket.Location =
                new Point(20, 130);

            txtTicket.Size =
                new Size(700, 250);

            txtTicket.Multiline = true;

            txtTicket.ScrollBars =
                ScrollBars.Vertical;

            txtTicket.Font =
                new Font(
                    "Segoe UI",
                    10F);

            // Buttons

            btnAnalyze.Text =
                "Analyze";

            btnAnalyze.BackColor =
                Color.FromArgb(0, 91, 172);

            btnAnalyze.ForeColor =
                Color.White;

            btnAnalyze.FlatStyle =
                FlatStyle.Flat;

            btnAnalyze.Location =
                new Point(20, 395);

            btnAnalyze.Size =
                new Size(140, 42);

            btnAnalyze.Click +=
                btnAnalyze_Click;

            btnSaveReport.Text =
                "Save Report";

            btnSaveReport.Location =
                new Point(170, 395);

            btnSaveReport.Size =
                new Size(140, 42);

            btnSaveReport.Click +=
                btnSaveReport_Click;

            btnExportHtml.Text =
                "Export HTML";

            btnExportHtml.Location =
                new Point(320, 395);

            btnExportHtml.Size =
                new Size(140, 42);

            btnExportHtml.Click +=
                btnExportHtml_Click;

            // Summary Group

            grpSummary.Text =
                "Executive Summary";

            grpSummary.Location =
                new Point(740, 130);

            grpSummary.Size =
                new Size(330, 310);

            // Labels

            lblDecisionText.Text =
                "Decision";

            lblDecisionText.Location =
                new Point(20, 40);

            lblDecisionText.AutoSize = true;

            lblPriorityText.Text =
                "Priority";

            lblPriorityText.Location =
                new Point(20, 90);

            lblPriorityText.AutoSize = true;

            lblScoreText.Text =
                "Health Score";

            lblScoreText.Location =
                new Point(20, 140);

            lblScoreText.AutoSize = true;

            lblWorkloadText.Text =
                "Workload";

            lblWorkloadText.Location =
                new Point(20, 190);

            lblWorkloadText.AutoSize = true;

            lblDecision.Text = "-";
            lblPriority.Text = "-";
            lblScore.Text = "-";
            lblWorkload.Text = "-";

            lblDecision.Location =
                new Point(120, 40);

            lblPriority.Location =
                new Point(120, 90);

            lblScore.Location =
                new Point(120, 140);

            lblWorkload.Location =
                new Point(120, 190);

            lblDecision.AutoSize = true;
            lblPriority.AutoSize = true;
            lblScore.AutoSize = true;
            lblWorkload.AutoSize = true;

            grpSummary.Controls.Add(
                lblDecisionText);

            grpSummary.Controls.Add(
                lblPriorityText);

            grpSummary.Controls.Add(
                lblScoreText);

            grpSummary.Controls.Add(
                lblWorkloadText);

            grpSummary.Controls.Add(
                lblDecision);

            grpSummary.Controls.Add(
                lblPriority);

            grpSummary.Controls.Add(
                lblScore);

            grpSummary.Controls.Add(
                lblWorkload);

            // Result

            txtResult.Location =
                new Point(20, 460);

            txtResult.Size =
                new Size(1050, 280);

            txtResult.ReadOnly = true;

            txtResult.Font =
                new Font(
                    "Consolas",
                    10F);

            // Form

            AutoScaleMode =
                AutoScaleMode.Font;

            ClientSize =
                new Size(1100, 770);

            Text =
                "AISC Upgrade Analyzer";

            StartPosition =
                FormStartPosition.CenterScreen;

            Controls.Add(
                pnlHeader);

            Controls.Add(
                lblTicket);

            Controls.Add(
                txtTicket);

            Controls.Add(
                btnAnalyze);

            Controls.Add(
                btnSaveReport);

            Controls.Add(
                btnExportHtml);

            Controls.Add(
                grpSummary);

            Controls.Add(
                txtResult);

            ResumeLayout(false);

            PerformLayout();
        }
    }
}