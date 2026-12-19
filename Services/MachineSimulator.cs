using AluminyumTesisi.Models;

namespace AluminyumTesisi.Services
{
    // Bir makinenin o anki canlı değerleri.
    public class MachineState
    {
        public Machine Machine { get; }
        public double Temperature { get; set; }
        public double Efficiency { get; set; }
        public int OutputQty { get; set; }

        // Sıcaklık sınırının üst üste kaç ölçümde aşıldığı (otomatik durdurma için)
        public int OverLimitTicks { get; set; }

        // Simülasyon makinenin durumunu değiştirdiyse true olur (sayfa bunu veritabanına yazar)
        public bool StatusChanged { get; set; }

        public bool IsRunning => Machine.Status == "Running";
        public bool IsAlarm => Temperature > Machine.MaxTemp;

        public MachineState(Machine machine)
        {
            Machine = machine;
        }
    }

    // Olay günlüğüne düşen bir satır (alarm, otomatik durdurma, kullanıcı işlemi...).
    public class SimulationEvent
    {
        public DateTime Time { get; } = DateTime.Now;
        public string Message { get; }
        public bool IsCritical { get; }

        public SimulationEvent(string message, bool isCritical = false)
        {
            Message = message;
            IsCritical = isCritical;
        }

        public override string ToString() => $"{Time:HH:mm:ss}  {Message}";
    }

    // Gerçek sensör olmadığı için makine değerlerini simüle eder.
    // Otomasyon kuralları:
    //   1) Sıcaklık MaxTemp'i geçerse ALARM verilir.
    //   2) Sınır üst üste InterlockTicks kez aşılırsa makine otomatik olarak
    //      "Fault" (arıza) durumuna alınır ve durdurulur (interlock).
    public class MachineSimulator
    {
        public const int InterlockTicks = 3;
        private const double AmbientTemp = 25;

        private readonly Random _rnd = new Random();

        public List<SimulationEvent> Tick(IEnumerable<MachineState> states)
        {
            var events = new List<SimulationEvent>();

            foreach (var s in states)
            {
                double max = s.Machine.MaxTemp;

                if (s.IsRunning)
                {
                    // Sıcaklık MaxTemp'in %85'i civarında dalgalanır, arada ani yükselme olur.
                    double target = max * 0.85;
                    s.Temperature += (target - s.Temperature) * 0.2 + (_rnd.NextDouble() - 0.5) * max * 0.06;
                    if (_rnd.NextDouble() < 0.06)
                        s.Temperature += max * 0.12;

                    if (s.Efficiency < 1) s.Efficiency = 80;   // makine yeni başlatıldıysa
                    s.Efficiency = Math.Clamp(s.Efficiency + (_rnd.NextDouble() - 0.5) * 6, 60, 99);
                    s.OutputQty = Math.Max(0, (int)(150 * s.Efficiency / 100) + _rnd.Next(-10, 11));

                    CheckAlarm(s, events);
                }
                else
                {
                    // Çalışmayan makine yavaşça ortam sıcaklığına soğur, üretim yok.
                    s.Temperature += (AmbientTemp - s.Temperature) * 0.15;
                    s.Efficiency = 0;
                    s.OutputQty = 0;
                    s.OverLimitTicks = 0;
                }

                s.Temperature = Math.Round(s.Temperature, 1);
                s.Efficiency = Math.Round(s.Efficiency, 1);
            }

            return events;
        }

        private static void CheckAlarm(MachineState s, List<SimulationEvent> events)
        {
            if (!s.IsAlarm)
            {
                if (s.OverLimitTicks > 0)
                    events.Add(new SimulationEvent($"{s.Machine.Code}: temperature back to normal ({s.Temperature:0.0} °C)"));
                s.OverLimitTicks = 0;
                return;
            }

            s.OverLimitTicks++;

            if (s.OverLimitTicks == 1)
            {
                events.Add(new SimulationEvent(
                    $"ALARM {s.Machine.Code}: {s.Temperature:0.0} °C > {s.Machine.MaxTemp:0} °C", true));
            }
            else if (s.OverLimitTicks >= InterlockTicks)
            {
                s.Machine.Status = "Fault";
                s.StatusChanged = true;
                s.OverLimitTicks = 0;
                events.Add(new SimulationEvent(
                    $"AUTO SHUTDOWN {s.Machine.Code}: limit exceeded {InterlockTicks} times, machine set to Fault", true));
            }
        }
    }
}
