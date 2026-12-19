namespace AluminyumTesisi.Pages
{
    partial class MachineCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblCode = new Label();
            lblStatus = new Label();
            lblName = new Label();
            lblTempTitle = new Label();
            lblTempValue = new Label();
            pnlTempBar = new Panel();
            lblEffTitle = new Label();
            lblEffValue = new Label();
            lblOutTitle = new Label();
            lblOutValue = new Label();
            btnChart = new Button();
            btnAction = new Button();
            btnMaintenance = new Button();
            SuspendLayout();
            //
            // lblCode
            //
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(15, 23, 42);
            lblCode.Location = new Point(16, 16);
            lblCode.Name = "lblCode";
            lblCode.Text = "CODE-01";
            //
            // lblStatus  (durum rozeti)
            //
            lblStatus.Font = new Font("Bahnschrift", 8.5F, FontStyle.Bold);
            lblStatus.Location = new Point(184, 17);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(100, 22);
            lblStatus.Text = "STATUS";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblName
            //
            lblName.AutoEllipsis = true;
            lblName.Font = new Font("Bahnschrift", 9.5F);
            lblName.ForeColor = Color.FromArgb(100, 116, 139);
            lblName.Location = new Point(16, 42);
            lblName.Name = "lblName";
            lblName.Size = new Size(268, 18);
            lblName.Text = "Machine name · Type";
            //
            // lblTempTitle
            //
            lblTempTitle.AutoSize = true;
            lblTempTitle.Font = new Font("Bahnschrift", 9F);
            lblTempTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTempTitle.Location = new Point(16, 76);
            lblTempTitle.Name = "lblTempTitle";
            lblTempTitle.Text = "Temperature";
            //
            // lblTempValue
            //
            lblTempValue.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
            lblTempValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTempValue.Location = new Point(110, 70);
            lblTempValue.Name = "lblTempValue";
            lblTempValue.Size = new Size(174, 24);
            lblTempValue.Text = "0 / 0 °C";
            lblTempValue.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlTempBar  (sıcaklık / MaxTemp çubuğu, kodda çiziliyor)
            //
            pnlTempBar.Location = new Point(16, 100);
            pnlTempBar.Name = "pnlTempBar";
            pnlTempBar.Size = new Size(268, 8);
            pnlTempBar.Paint += pnlTempBar_Paint;
            //
            // lblEffTitle
            //
            lblEffTitle.AutoSize = true;
            lblEffTitle.Font = new Font("Bahnschrift", 9F);
            lblEffTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblEffTitle.Location = new Point(16, 122);
            lblEffTitle.Name = "lblEffTitle";
            lblEffTitle.Text = "Efficiency";
            //
            // lblEffValue
            //
            lblEffValue.AutoSize = true;
            lblEffValue.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
            lblEffValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblEffValue.Location = new Point(16, 140);
            lblEffValue.Name = "lblEffValue";
            lblEffValue.Text = "0%";
            //
            // lblOutTitle
            //
            lblOutTitle.AutoSize = true;
            lblOutTitle.Font = new Font("Bahnschrift", 9F);
            lblOutTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblOutTitle.Location = new Point(150, 122);
            lblOutTitle.Name = "lblOutTitle";
            lblOutTitle.Text = "Output (units/h)";
            //
            // lblOutValue
            //
            lblOutValue.AutoSize = true;
            lblOutValue.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
            lblOutValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblOutValue.Location = new Point(150, 140);
            lblOutValue.Name = "lblOutValue";
            lblOutValue.Text = "0";
            //
            // btnChart
            //
            btnChart.Location = new Point(16, 176);
            btnChart.Name = "btnChart";
            btnChart.Size = new Size(130, 34);
            btnChart.TabIndex = 0;
            btnChart.Text = "Chart";
            btnChart.Click += btnChart_Click;
            //
            // btnAction  (Başlat / Durdur / Sıfırla)
            //
            btnAction.Location = new Point(154, 176);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(130, 34);
            btnAction.TabIndex = 1;
            btnAction.Text = "Start";
            btnAction.Click += btnAction_Click;
            //
            // btnMaintenance  (Bakıma Al: Admin ve işçi kullanabilir)
            //
            btnMaintenance.Location = new Point(16, 218);
            btnMaintenance.Name = "btnMaintenance";
            btnMaintenance.Size = new Size(268, 32);
            btnMaintenance.TabIndex = 2;
            btnMaintenance.Text = "Maintenance";
            btnMaintenance.Click += btnMaintenance_Click;
            //
            // MachineCard
            //
            BackColor = Color.White;
            Controls.Add(lblCode);
            Controls.Add(lblStatus);
            Controls.Add(lblName);
            Controls.Add(lblTempTitle);
            Controls.Add(lblTempValue);
            Controls.Add(pnlTempBar);
            Controls.Add(lblEffTitle);
            Controls.Add(lblEffValue);
            Controls.Add(lblOutTitle);
            Controls.Add(lblOutValue);
            Controls.Add(btnChart);
            Controls.Add(btnAction);
            Controls.Add(btnMaintenance);
            Font = new Font("Bahnschrift", 9.5F);
            Margin = new Padding(0, 0, 16, 16);
            Name = "MachineCard";
            Size = new Size(300, 266);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCode;
        private Label lblStatus;
        private Label lblName;
        private Label lblTempTitle;
        private Label lblTempValue;
        private Panel pnlTempBar;
        private Label lblEffTitle;
        private Label lblEffValue;
        private Label lblOutTitle;
        private Label lblOutValue;
        private Button btnChart;
        private Button btnAction;
        private Button btnMaintenance;
    }
}
