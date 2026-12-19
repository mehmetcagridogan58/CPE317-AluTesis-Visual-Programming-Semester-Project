using AluminyumTesisi.Data;
using AluminyumTesisi.Forms;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;
using AluminyumTesisi.Services;

namespace AluminyumTesisi.Pages
{
    // "Otomasyonlar" sayfası: fabrikadaki makinelerin canlı görünümü.
    //   - Admin bütün makineleri, işçi sadece atandığı makineleri görür.
    //   - Değerler 3 saniyede bir simüle edilir ve MachineLogs tablosuna yazılır.
    //   - Sıcaklık sınırı aşılınca kart kırmızı olur; üst üste aşılırsa makine otomatik durdurulur.
    public partial class AutomationPage : UserControl
    {
        private const int MaxEvents = 50;

        private readonly User _currentUser;
        private readonly MachineRepository _machineRepo = new MachineRepository();
        private readonly MachineLogRepository _logRepo = new MachineLogRepository();
        private readonly PermissionRepository _permRepo = new PermissionRepository();
        private readonly MachineSimulator _simulator = new MachineSimulator();

        private readonly List<MachineCard> _cards = new List<MachineCard>();

        private Label _kpiRunning, _kpiEfficiency, _kpiOutput, _kpiAlarms;

        public AutomationPage(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            Theme.AddBorder(pnlEvents);
            CreateKpiCards();
            LoadMachines();
            UpdateKpis();

            AddEvent(new SimulationEvent($"{_currentUser.FullName} logged in, monitoring started."));
            simTimer.Start();
        }

        // ---------- Kurulum ----------

        private void CreateKpiCards()
        {
            _kpiRunning    = AddKpiCard(0, "Running Machines");
            _kpiEfficiency = AddKpiCard(1, "Average Efficiency");
            _kpiOutput     = AddKpiCard(2, "Total Output (units/h)");
            _kpiAlarms     = AddKpiCard(3, "Active Alarms");
        }

        private Label AddKpiCard(int column, string title)
        {
            var card = new Panel
            {
                BackColor = Theme.Surface,
                Dock = DockStyle.Fill,
                Margin = new Padding(column == 0 ? 0 : 8, 0, column == 3 ? 0 : 8, 0)
            };
            Theme.AddBorder(card);

            var lblTitle = new Label
            {
                Text = title,
                AutoSize = true,
                Font = Theme.GetFont(9.5F),
                ForeColor = Theme.TextMuted,
                Location = new Point(18, 14)
            };
            var lblValue = new Label
            {
                Text = "-",
                AutoSize = true,
                Font = Theme.GetFont(20F, FontStyle.Bold),
                ForeColor = Theme.Text,
                Location = new Point(16, 38)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            tlpKpis.Controls.Add(card, column, 0);
            return lblValue;
        }

        private void LoadMachines()
        {
            try
            {
                List<Machine> machines = _currentUser.IsAdmin
                    ? _machineRepo.GetAll()
                    : _permRepo.GetAuthorizedMachines(_currentUser.Id);

                flpMachines.SuspendLayout();
                foreach (var m in machines)
                {
                    var state = new MachineState(m);

                    // Başlangıç değerleri: makinenin son ölçüm kaydı (yoksa ortam sıcaklığı)
                    MachineLog last = _logRepo.GetByMachine(m.Id).LastOrDefault();
                    state.Temperature = last?.Temperature ?? 25;
                    state.Efficiency = m.Status == "Running" ? (last?.Efficiency ?? 80) : 0;
                    state.OutputQty = m.Status == "Running" ? (last?.OutputQty ?? 0) : 0;

                    bool canChart = _currentUser.IsAdmin || _permRepo.CanViewChart(_currentUser.Id, m.Id);

                    var card = new MachineCard(state, _currentUser.IsAdmin, canChart);
                    card.ChartRequested += Card_ChartRequested;
                    card.StatusChangeRequested += Card_StatusChangeRequested;
                    _cards.Add(card);
                    flpMachines.Controls.Add(card);
                }
                lblEmpty.Visible = _cards.Count == 0;
                flpMachines.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load machines:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Simülasyon döngüsü ----------

        private void simTimer_Tick(object sender, EventArgs e)
        {
            var states = _cards.Select(c => c.State).ToList();
            List<SimulationEvent> events = _simulator.Tick(states);

            try
            {
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                foreach (var s in states)
                {
                    // Otomatik durdurma olduysa yeni durumu veritabanına yaz
                    if (s.StatusChanged)
                    {
                        _machineRepo.UpdateStatus(s.Machine.Id, s.Machine.Status);
                        s.StatusChanged = false;
                    }

                    // Çalışan makinelerin ölçümü loglanır (grafikler buradan beslenir)
                    if (s.IsRunning)
                    {
                        _logRepo.Add(new MachineLog
                        {
                            MachineId = s.Machine.Id,
                            Temperature = s.Temperature,
                            Efficiency = s.Efficiency,
                            OutputQty = s.OutputQty,
                            RecordedAt = now
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Veritabanı hatasında simülasyonu durdur, aynı hatayı her 3 saniyede bir göstermeyelim.
                simTimer.Stop();
                AddEvent(new SimulationEvent("Database error, live monitoring stopped: " + ex.Message, true));
            }

            foreach (var ev in events) AddEvent(ev);
            foreach (var card in _cards) card.UpdateView();
            UpdateKpis();
        }

        private void UpdateKpis()
        {
            var states = _cards.Select(c => c.State).ToList();
            var running = states.Where(s => s.IsRunning).ToList();
            int alarms = running.Count(s => s.IsAlarm) + states.Count(s => s.Machine.Status == "Fault");

            _kpiRunning.Text = $"{running.Count} / {states.Count}";
            _kpiEfficiency.Text = running.Count > 0 ? $"{running.Average(s => s.Efficiency):0.0}%" : "-";
            _kpiOutput.Text = running.Sum(s => s.OutputQty).ToString();
            _kpiAlarms.Text = alarms.ToString();
            _kpiAlarms.ForeColor = alarms > 0 ? Theme.Danger : Theme.Success;
        }

        // ---------- Kart olayları ----------

        private void Card_StatusChangeRequested(object sender, string newStatus)
        {
            var card = (MachineCard)sender;
            var m = card.State.Machine;

            try
            {
                _machineRepo.UpdateStatus(m.Id, newStatus);
                string old = m.Status;
                m.Status = newStatus;
                card.State.OverLimitTicks = 0;
                AddEvent(new SimulationEvent($"{m.Code}: {StatusText(old)} → {StatusText(newStatus)} ({_currentUser.Username})"));
                card.UpdateView();
                UpdateKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not change machine status:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Card_ChartRequested(object sender, EventArgs e)
        {
            var card = (MachineCard)sender;
            try
            {
                using (var chart = new ChartForm(card.State.Machine))
                    chart.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open chart:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string StatusText(string status) => status switch
        {
            "Running" => "Running",
            "Stopped" => "Stopped",
            "Maintenance" => "Maintenance",
            "Fault" => "Fault",
            _ => status
        };

        // ---------- Olay günlüğü ----------

        private void AddEvent(SimulationEvent ev)
        {
            lstEvents.Items.Insert(0, ev);   // en yeni en üstte
            while (lstEvents.Items.Count > MaxEvents)
                lstEvents.Items.RemoveAt(lstEvents.Items.Count - 1);
        }

        private void lstEvents_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var ev = (SimulationEvent)lstEvents.Items[e.Index];

            using (var bg = new SolidBrush(ev.IsCritical ? Theme.DangerLight : Theme.Surface))
                e.Graphics.FillRectangle(bg, e.Bounds);

            using (var timeBrush = new SolidBrush(Theme.TextMuted))
            using (var textBrush = new SolidBrush(ev.IsCritical ? Theme.Danger : Theme.Text))
            using (var bold = Theme.GetFont(9F, ev.IsCritical ? FontStyle.Bold : FontStyle.Regular))
            {
                e.Graphics.DrawString(ev.Time.ToString("HH:mm:ss"), lstEvents.Font, timeBrush, e.Bounds.X + 4, e.Bounds.Y + 4);
                var textRect = new RectangleF(e.Bounds.X + 4, e.Bounds.Y + 20, e.Bounds.Width - 8, e.Bounds.Height - 20);
                e.Graphics.DrawString(ev.Message, bold, textBrush, textRect, new StringFormat { Trimming = StringTrimming.EllipsisCharacter });
            }

            using (var pen = new Pen(Theme.Border))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }
    }
}
