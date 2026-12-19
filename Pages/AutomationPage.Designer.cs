namespace AluminyumTesisi.Pages
{
    partial class AutomationPage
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
            components = new System.ComponentModel.Container();
            tlpKpis = new TableLayoutPanel();
            pnlEvents = new Panel();
            lstEvents = new ListBox();
            lblEventsTitle = new Label();
            pnlEventsSpacer = new Panel();
            flpMachines = new FlowLayoutPanel();
            lblEmpty = new Label();
            simTimer = new System.Windows.Forms.Timer(components);
            pnlEvents.SuspendLayout();
            flpMachines.SuspendLayout();
            SuspendLayout();
            //
            // tlpKpis  (üstteki 4 özet kutucuğu; içleri kodda oluşturuluyor)
            //
            tlpKpis.ColumnCount = 4;
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.Dock = DockStyle.Top;
            tlpKpis.Name = "tlpKpis";
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpis.Size = new Size(980, 104);
            tlpKpis.Padding = new Padding(0, 0, 0, 16);
            //
            // pnlEvents  (sağdaki olay günlüğü)
            //
            pnlEvents.BackColor = Color.White;
            pnlEvents.Controls.Add(lstEvents);
            pnlEvents.Controls.Add(lblEventsTitle);
            pnlEvents.Dock = DockStyle.Right;
            pnlEvents.Name = "pnlEvents";
            pnlEvents.Padding = new Padding(16, 0, 12, 12);
            pnlEvents.Size = new Size(320, 440);
            //
            // lblEventsTitle
            //
            lblEventsTitle.Dock = DockStyle.Top;
            lblEventsTitle.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
            lblEventsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblEventsTitle.Name = "lblEventsTitle";
            lblEventsTitle.Size = new Size(292, 48);
            lblEventsTitle.Text = "Live Event Log";
            lblEventsTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lstEvents
            //
            lstEvents.BorderStyle = BorderStyle.None;
            lstEvents.Dock = DockStyle.Fill;
            lstEvents.DrawMode = DrawMode.OwnerDrawFixed;
            lstEvents.Font = new Font("Bahnschrift", 9F);
            lstEvents.IntegralHeight = false;
            lstEvents.ItemHeight = 60;
            lstEvents.Name = "lstEvents";
            lstEvents.DrawItem += lstEvents_DrawItem;
            //
            // pnlEventsSpacer  (kartlar ile olay günlüğü arasındaki boşluk)
            //
            pnlEventsSpacer.Dock = DockStyle.Right;
            pnlEventsSpacer.Name = "pnlEventsSpacer";
            pnlEventsSpacer.Size = new Size(4, 440);
            //
            // flpMachines  (makine kartları ızgarası)
            //
            flpMachines.AutoScroll = true;
            flpMachines.Controls.Add(lblEmpty);
            flpMachines.Dock = DockStyle.Fill;
            flpMachines.Name = "flpMachines";
            //
            // lblEmpty
            //
            lblEmpty.AutoSize = true;
            lblEmpty.Font = new Font("Bahnschrift", 11F);
            lblEmpty.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmpty.Margin = new Padding(8);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Text = "No machines are assigned to you.";
            lblEmpty.Visible = false;
            //
            // simTimer  (canlı simülasyon, 3 saniyede bir)
            //
            simTimer.Interval = 3000;
            simTimer.Tick += simTimer_Tick;
            //
            // AutomationPage
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(flpMachines);
            Controls.Add(pnlEventsSpacer);
            Controls.Add(pnlEvents);
            Controls.Add(tlpKpis);
            Font = new Font("Bahnschrift", 9.5F);
            Name = "AutomationPage";
            Size = new Size(980, 560);
            pnlEvents.ResumeLayout(false);
            flpMachines.ResumeLayout(false);
            flpMachines.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKpis;
        private Panel pnlEvents;
        private ListBox lstEvents;
        private Label lblEventsTitle;
        private Panel pnlEventsSpacer;
        private FlowLayoutPanel flpMachines;
        private Label lblEmpty;
        private System.Windows.Forms.Timer simTimer;
    }
}
