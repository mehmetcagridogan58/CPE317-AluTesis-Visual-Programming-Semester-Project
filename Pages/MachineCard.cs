using AluminyumTesisi.Helpers;
using AluminyumTesisi.Services;

namespace AluminyumTesisi.Pages
{
    // Fabrika görünümünde tek bir makineyi gösteren kart.
    public partial class MachineCard : UserControl
    {
        public MachineState State { get; }

        private readonly bool _isAdmin;
        private readonly bool _canViewChart;

        // Sayfa bu olayları dinler (grafik aç, durum değiştir).
        public event EventHandler ChartRequested;
        public event EventHandler<string> StatusChangeRequested;   // yeni durum: Running / Stopped / Maintenance

        public MachineCard(MachineState state, bool isAdmin, bool canViewChart)
        {
            InitializeComponent();
            State = state;
            _isAdmin = isAdmin;
            _canViewChart = canViewChart;

            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            Theme.StylePrimaryButton(btnChart);
            btnMaintenance.FlatStyle = FlatStyle.Flat;
            btnMaintenance.FlatAppearance.BorderColor = Theme.Warning;
            btnMaintenance.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 243, 199);
            btnMaintenance.BackColor = Theme.Surface;
            btnMaintenance.Font = Theme.GetFont(9.5F, FontStyle.Bold);
            btnMaintenance.Cursor = Cursors.Hand;
            btnChart.Font = Theme.GetFont(9.5F, FontStyle.Bold);

            lblCode.Text = state.Machine.Code;
            lblName.Text = $"{state.Machine.Name} · {state.Machine.MachineType}";

            btnChart.Enabled = _canViewChart;
            if (!_canViewChart)
            {
                btnChart.Text = "Chart (no access)";
                btnChart.BackColor = Theme.Hover;
                btnChart.ForeColor = Theme.TextMuted;
            }

            UpdateView();
        }

        // Canlı değerler değişince sayfa bunu çağırır.
        public void UpdateView()
        {
            var m = State.Machine;
            bool alarm = State.IsRunning && State.IsAlarm;

            lblTempValue.Text = $"{State.Temperature:0.0} / {m.MaxTemp:0} °C";
            lblTempValue.ForeColor = alarm ? Theme.Danger : Theme.Text;
            lblEffValue.Text = $"{State.Efficiency:0.0}%";
            lblOutValue.Text = State.OutputQty.ToString();

            // Durum rozeti
            (string text, Color fore, Color back) = m.Status switch
            {
                "Running"     => ("RUNNING", Theme.Success, Color.FromArgb(220, 252, 231)),
                "Maintenance" => ("MAINTENANCE", Theme.Warning, Color.FromArgb(254, 243, 199)),
                "Fault"       => ("FAULT",     Theme.Danger,  Theme.DangerLight),
                _             => ("STOPPED",     Theme.TextMuted, Theme.Hover)
            };
            if (alarm) (text, fore, back) = ("ALARM", Color.White, Theme.Danger);
            lblStatus.Text = text;
            lblStatus.ForeColor = fore;
            lblStatus.BackColor = back;

            // Aksiyon butonu
            switch (m.Status)
            {
                case "Running":
                    SetActionButton("Stop", true, danger: true);
                    break;
                case "Stopped":
                    SetActionButton("Start", true, danger: false);
                    break;
                case "Fault":
                    SetActionButton(_isAdmin ? "Reset Fault" : "Fault (Manager)", _isAdmin, danger: false);
                    break;
                default: // Maintenance: bakımı Admin de işçi de bitirebilir
                    SetActionButton("End Maintenance", true, danger: false);
                    break;
            }

            // Bakıma Al: Admin ve işçi kullanabilir; makine zaten bakımdaysa pasif.
            bool inMaintenance = m.Status == "Maintenance";
            btnMaintenance.Enabled = !inMaintenance;
            btnMaintenance.Text = inMaintenance ? "In Maintenance" : "Maintenance";
            btnMaintenance.ForeColor = inMaintenance ? Theme.TextMuted : Theme.Warning;

            BackColor = alarm || m.Status == "Fault" ? Theme.DangerLight : Theme.Surface;
            pnlTempBar.BackColor = BackColor;
            pnlTempBar.Invalidate();
            Invalidate();
        }

        private void SetActionButton(string text, bool enabled, bool danger)
        {
            btnAction.Text = text;
            btnAction.Enabled = enabled;
            if (danger) Theme.StyleDangerButton(btnAction);
            else
            {
                btnAction.FlatStyle = FlatStyle.Flat;
                btnAction.FlatAppearance.BorderSize = 1;
                btnAction.FlatAppearance.BorderColor = Theme.Primary;
                btnAction.FlatAppearance.MouseOverBackColor = Theme.PrimaryLight;
                btnAction.BackColor = Theme.Surface;
                btnAction.ForeColor = enabled ? Theme.Primary : Theme.TextMuted;
                btnAction.Cursor = Cursors.Hand;
            }
            btnAction.Font = Theme.GetFont(9.5F, FontStyle.Bold);
        }

        // Kart çerçevesi: normalde ince gri, alarm/arızada kalın kırmızı + üstte renkli şerit.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            bool danger = (State.IsRunning && State.IsAlarm) || State.Machine.Status == "Fault";
            Color stripe = State.Machine.Status switch
            {
                "Running" => Theme.Success,
                "Maintenance" => Theme.Warning,
                "Fault" => Theme.Danger,
                _ => Theme.Border
            };
            if (danger) stripe = Theme.Danger;

            using (var brush = new SolidBrush(stripe))
                e.Graphics.FillRectangle(brush, 0, 0, Width, 4);

            using (var pen = new Pen(danger ? Theme.Danger : Theme.Border, danger ? 2 : 1))
                e.Graphics.DrawRectangle(pen, danger ? 1 : 0, danger ? 1 : 0, Width - (danger ? 2 : 1), Height - (danger ? 2 : 1));
        }

        // Sıcaklık çubuğu: doluluk = Sıcaklık / MaxTemp. %90 üstü turuncu, sınır üstü kırmızı.
        private void pnlTempBar_Paint(object sender, PaintEventArgs e)
        {
            var r = pnlTempBar.ClientRectangle;
            double ratio = Math.Clamp(State.Temperature / State.Machine.MaxTemp, 0, 1);
            Color fill = ratio >= 1 ? Theme.Danger : ratio >= 0.9 ? Theme.Warning : Theme.Primary;

            using (var bg = new SolidBrush(Theme.Hover))
                e.Graphics.FillRectangle(bg, r);
            using (var fg = new SolidBrush(fill))
                e.Graphics.FillRectangle(fg, 0, 0, (int)(r.Width * ratio), r.Height);
        }

        private void btnChart_Click(object sender, EventArgs e) => ChartRequested?.Invoke(this, EventArgs.Empty);

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show(
                $"Put {State.Machine.Code} into maintenance?\nIf it is running, it will be stopped and production will halt.",
                "Maintenance", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                StatusChangeRequested?.Invoke(this, "Maintenance");
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            string newStatus = State.Machine.Status == "Running" ? "Stopped"
                             : State.Machine.Status == "Stopped" ? "Running"
                             : "Stopped";   // Fault -> Stopped (sadece Admin), Maintenance -> Stopped
            StatusChangeRequested?.Invoke(this, newStatus);
        }
    }
}
