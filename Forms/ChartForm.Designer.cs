namespace AluminyumTesisi.Forms
{
    partial class ChartForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlTop = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            grpMetric = new GroupBox();
            rbTemp = new RadioButton();
            rbEff = new RadioButton();
            rbOutput = new RadioButton();
            cmbCount = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblDateError = new Label();
            pnlChart = new Panel();
            refreshTimer = new System.Windows.Forms.Timer(components);
            pnlTop.SuspendLayout();
            grpMetric.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(grpMetric);
            pnlTop.Controls.Add(cmbCount);
            pnlTop.Controls.Add(lblFrom);
            pnlTop.Controls.Add(dtpFrom);
            pnlTop.Controls.Add(lblTo);
            pnlTop.Controls.Add(dtpTo);
            pnlTop.Controls.Add(lblDateError);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(900, 124);
            pnlTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Bahnschrift", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(22, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(85, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Machine";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Bahnschrift", 9.5F);
            lblSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblSub.Location = new Point(24, 44);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(136, 16);
            lblSub.TabIndex = 1;
            lblSub.Text = "Measurement records";
            // 
            // grpMetric
            // 
            grpMetric.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpMetric.Controls.Add(rbTemp);
            grpMetric.Controls.Add(rbEff);
            grpMetric.Controls.Add(rbOutput);
            grpMetric.Font = new Font("Bahnschrift", 9F);
            grpMetric.ForeColor = Color.FromArgb(100, 116, 139);
            grpMetric.Location = new Point(432, 6);
            grpMetric.Name = "grpMetric";
            grpMetric.Size = new Size(318, 60);
            grpMetric.TabIndex = 2;
            grpMetric.TabStop = false;
            grpMetric.Text = "Metric to show";
            // 
            // rbTemp
            // 
            rbTemp.AutoSize = true;
            rbTemp.Checked = true;
            rbTemp.Cursor = Cursors.Hand;
            rbTemp.Font = new Font("Bahnschrift", 10F);
            rbTemp.ForeColor = Color.FromArgb(15, 23, 42);
            rbTemp.Location = new Point(12, 26);
            rbTemp.Name = "rbTemp";
            rbTemp.Size = new Size(108, 21);
            rbTemp.TabIndex = 0;
            rbTemp.TabStop = true;
            rbTemp.Text = "Temperature";
            rbTemp.CheckedChanged += Options_Changed;
            // 
            // rbEff
            // 
            rbEff.AutoSize = true;
            rbEff.Cursor = Cursors.Hand;
            rbEff.Font = new Font("Bahnschrift", 10F);
            rbEff.ForeColor = Color.FromArgb(15, 23, 42);
            rbEff.Location = new Point(126, 26);
            rbEff.Name = "rbEff";
            rbEff.Size = new Size(87, 21);
            rbEff.TabIndex = 1;
            rbEff.Text = "Efficiency";
            rbEff.CheckedChanged += Options_Changed;
            // 
            // rbOutput
            // 
            rbOutput.AutoSize = true;
            rbOutput.Cursor = Cursors.Hand;
            rbOutput.Font = new Font("Bahnschrift", 10F);
            rbOutput.ForeColor = Color.FromArgb(15, 23, 42);
            rbOutput.Location = new Point(219, 26);
            rbOutput.Name = "rbOutput";
            rbOutput.Size = new Size(69, 21);
            rbOutput.TabIndex = 2;
            rbOutput.Text = "Output";
            rbOutput.CheckedChanged += Options_Changed;
            // 
            // cmbCount
            // 
            cmbCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbCount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCount.FlatStyle = FlatStyle.Flat;
            cmbCount.Font = new Font("Bahnschrift", 10.5F);
            cmbCount.Items.AddRange(new object[] { "Last 30 records", "Last 60 records", "Last 120 records" });
            cmbCount.Location = new Point(760, 24);
            cmbCount.Name = "cmbCount";
            cmbCount.Size = new Size(118, 25);
            cmbCount.TabIndex = 3;
            cmbCount.SelectedIndexChanged += Options_Changed;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Bahnschrift", 9.5F);
            lblFrom.ForeColor = Color.FromArgb(100, 116, 139);
            lblFrom.Location = new Point(24, 86);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(41, 16);
            lblFrom.TabIndex = 4;
            lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "MM/dd/yyyy";
            dtpFrom.Font = new Font("Bahnschrift", 10F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(100, 82);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 24);
            dtpFrom.TabIndex = 5;
            dtpFrom.ValueChanged += Options_Changed;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Bahnschrift", 9.5F);
            lblTo.ForeColor = Color.FromArgb(100, 116, 139);
            lblTo.Location = new Point(250, 86);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(22, 16);
            lblTo.TabIndex = 6;
            lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "MM/dd/yyyy";
            dtpTo.Font = new Font("Bahnschrift", 10F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(296, 82);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 24);
            dtpTo.TabIndex = 7;
            dtpTo.ValueChanged += Options_Changed;
            // 
            // lblDateError
            // 
            lblDateError.AutoSize = true;
            lblDateError.Font = new Font("Bahnschrift", 9.5F, FontStyle.Bold);
            lblDateError.ForeColor = Color.FromArgb(220, 38, 38);
            lblDateError.Location = new Point(444, 86);
            lblDateError.Name = "lblDateError";
            lblDateError.Size = new Size(208, 16);
            lblDateError.TabIndex = 8;
            lblDateError.Text = "Start date cannot be after end date.";
            lblDateError.Visible = false;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(0, 124);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(900, 436);
            pnlChart.TabIndex = 0;
            pnlChart.Paint += pnlChart_Paint;
            pnlChart.Resize += pnlChart_Resize;
            // 
            // refreshTimer
            // 
            refreshTimer.Interval = 3000;
            refreshTimer.Tick += refreshTimer_Tick;
            // 
            // ChartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(900, 560);
            Controls.Add(pnlChart);
            Controls.Add(pnlTop);
            Font = new Font("Bahnschrift", 9.5F);
            MinimumSize = new Size(700, 450);
            Name = "ChartForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Machine Chart";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            grpMetric.ResumeLayout(false);
            grpMetric.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private Label lblSub;
        private GroupBox grpMetric;
        private RadioButton rbTemp;
        private RadioButton rbEff;
        private RadioButton rbOutput;
        private ComboBox cmbCount;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblDateError;
        private Panel pnlChart;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
