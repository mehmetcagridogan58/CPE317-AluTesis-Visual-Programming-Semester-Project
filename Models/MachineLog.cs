using System.ComponentModel;

namespace AluminyumTesisi.Models
{
    public class MachineLog
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [Browsable(false)]
        public int MachineId { get; set; }

        [DisplayName("Temperature (°C)")]
        public double Temperature { get; set; }

        [DisplayName("Efficiency (%)")]
        public double Efficiency { get; set; }

        [DisplayName("Output Qty")]
        public int OutputQty { get; set; }

        [DisplayName("Recorded At")]
        public string RecordedAt { get; set; }
    }
}