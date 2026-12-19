using System.Drawing.Drawing2D;
using AluminyumTesisi.Data;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;

namespace AluminyumTesisi.Forms
{
    // Bir makinenin MachineLogs kayıtlarından çizilen çizgi grafiği.
    // Grafik hazır kontrol kullanılmadan, GDI+ (Graphics) ile elle çiziliyor.
    public partial class ChartForm : Form
    {
        private readonly Machine _machine;
        private readonly MachineLogRepository _logRepo = new MachineLogRepository();
        private List<MachineLog> _logs = new List<MachineLog>();

        public ChartForm(Machine machine)
        {
            InitializeComponent();
            _machine = machine;

            // Grafik titremesin diye panelde çift tamponlama açılıyor.
            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(pnlChart, true);

            Theme.AddBorder(pnlTop, top: false, left: false, right: false);
            lblTitle.Text = $"{machine.Code} - {machine.Name}";
            Text = $"Chart - {machine.Code}";

            // Varsayılan tarih aralığı: dün - bugün
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = DateTime.Today.AddDays(-1);

            cmbCount.SelectedIndex = 0;   // bu satır LoadLogs'u da tetikler
            refreshTimer.Start();
        }

        private int SelectedCount => cmbCount.SelectedIndex switch { 1 => 60, 2 => 120, _ => 30 };

        private void LoadLogs()
        {
            try
            {
                // Seçilen tarih aralığındaki kayıtlar (arkadaşımızın repository metodu
                // fromDate/toDate parametrelerini zaten destekliyor), sonra son N kayıt.
                var all = _logRepo.GetByMachine(_machine.Id, dtpFrom.Value.Date, dtpTo.Value.Date);
                _logs = all.Skip(Math.Max(0, all.Count - SelectedCount)).ToList();
                lblSub.Text = _logs.Count == 0
                    ? "No records in the selected date range"
                    : $"{_logs.Count} records  ·  {_logs.First().RecordedAt}  →  {_logs.Last().RecordedAt}";
            }
            catch (Exception ex)
            {
                refreshTimer.Stop();
                _logs = new List<MachineLog>();
                MessageBox.Show("Could not read records:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            pnlChart.Invalidate();
        }

        // RadioButton değişince iki olay gelir (biri kalkar, biri seçilir); sadece seçileni işliyoruz.
        private void Options_Changed(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked) return;
            if (cmbCount.SelectedIndex < 0 || _machine == null) return;

            // Doğrulama: başlangıç tarihi bitişten sonra olamaz
            bool validRange = dtpFrom.Value.Date <= dtpTo.Value.Date;
            lblDateError.Visible = !validRange;
            if (!validRange) return;

            LoadLogs();
        }

        // 0 = Sıcaklık, 1 = Verim, 2 = Üretim
        private int SelectedMetric => rbEff.Checked ? 1 : rbOutput.Checked ? 2 : 0;

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!lblDateError.Visible) LoadLogs();
        }

        private double GetValue(MachineLog log) => SelectedMetric switch
        {
            1 => log.Efficiency,
            2 => log.OutputQty,
            _ => log.Temperature
        };

        // ---------- GDI+ çizim ----------

        // Pencere boyutu değişince grafik yeniden çizilsin
        private void pnlChart_Resize(object sender, EventArgs e) => pnlChart.Invalidate();

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Surface);

            using var font = Theme.GetFont(8.5F);
            using var mutedBrush = new SolidBrush(Theme.TextMuted);

            if (_logs.Count < 2)
            {
                using var bigFont = Theme.GetFont(11F);
                g.DrawString("At least 2 records are needed to draw a chart.", bigFont, mutedBrush, 40, 40);
                return;
            }

            // Çizim alanı (eksen yazıları için kenarlarda boşluk)
            var area = new Rectangle(70, 30, pnlChart.Width - 110, pnlChart.Height - 80);
            if (area.Width < 50 || area.Height < 50) return;

            bool isTemp = SelectedMetric == 0;
            var values = _logs.Select(GetValue).ToList();

            double min = values.Min(), max = values.Max();
            if (isTemp) max = Math.Max(max, _machine.MaxTemp);   // sınır çizgisi de görünsün
            if (SelectedMetric == 1) { min = Math.Min(min, 50); max = 100; }
            double pad = (max - min) * 0.1;
            if (pad == 0) pad = 1;
            min = Math.Max(0, min - pad);
            max += pad;

            float X(int i) => area.Left + (float)i / (values.Count - 1) * area.Width;
            float Y(double v) => area.Bottom - (float)((v - min) / (max - min)) * area.Height;

            // Yatay ızgara çizgileri + Y ekseni değerleri
            using (var gridPen = new Pen(Theme.Border))
            {
                for (int i = 0; i <= 5; i++)
                {
                    double v = min + (max - min) * i / 5;
                    float y = Y(v);
                    g.DrawLine(gridPen, area.Left, y, area.Right, y);
                    g.DrawString(v.ToString("0"), font, mutedBrush, 10, y - 8);
                }
            }

            // X ekseni: kayıt saatleri (en fazla 6 etiket)
            int step = Math.Max(1, values.Count / 6);
            for (int i = 0; i < values.Count; i += step)
            {
                string time = _logs[i].RecordedAt.Length >= 16 ? _logs[i].RecordedAt.Substring(11, 5) : _logs[i].RecordedAt;
                g.DrawString(time, font, mutedBrush, X(i) - 16, area.Bottom + 8);
            }

            // Sıcaklıkta MaxTemp sınır çizgisi (kesikli kırmızı)
            if (isTemp)
            {
                using var limitPen = new Pen(Theme.Danger, 1.5f) { DashStyle = DashStyle.Dash };
                using var dangerBrush = new SolidBrush(Theme.Danger);
                float y = Y(_machine.MaxTemp);
                g.DrawLine(limitPen, area.Left, y, area.Right, y);
                g.DrawString($"Limit {_machine.MaxTemp:0} °C", font, dangerBrush, area.Right - 90, y - 18);
            }

            // Çizginin altını hafif mavi doldur
            var points = values.Select((v, i) => new PointF(X(i), Y(v))).ToArray();
            using (var fillPath = new GraphicsPath())
            {
                fillPath.AddLines(points);
                fillPath.AddLine(points[^1], new PointF(points[^1].X, area.Bottom));
                fillPath.AddLine(new PointF(points[^1].X, area.Bottom), new PointF(points[0].X, area.Bottom));
                fillPath.CloseFigure();
                using var fillBrush = new SolidBrush(Color.FromArgb(30, Theme.Primary));
                g.FillPath(fillBrush, fillPath);
            }

            // Ana çizgi
            using (var linePen = new Pen(Theme.Primary, 2.5f))
                g.DrawLines(linePen, points);

            // Noktalar: sınırı aşan sıcaklıklar kırmızı
            using (var dot = new SolidBrush(Theme.Primary))
            using (var redDot = new SolidBrush(Theme.Danger))
            {
                for (int i = 0; i < points.Length; i++)
                {
                    bool over = isTemp && values[i] > _machine.MaxTemp;
                    float r = over ? 5 : 3;
                    g.FillEllipse(over ? redDot : dot, points[i].X - r, points[i].Y - r, r * 2, r * 2);
                }
            }

            // Son değer
            using var valueBrush = new SolidBrush(Theme.Text);
            using var bold = Theme.GetFont(10F, FontStyle.Bold);
            g.DrawString($"Last: {values[^1]:0.0}", bold, valueBrush, area.Left, 6);
        }
    }
}
