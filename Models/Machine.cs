using System.ComponentModel;

namespace AluminyumTesisi.Models
{
    // Machines tablosundaki bir satır.
    public class Machine
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [DisplayName("Code")]
        public string Code { get; set; }

        [DisplayName("Machine Name")]
        public string Name { get; set; }

        [DisplayName("Type")]
        public string MachineType { get; set; }

        [DisplayName("Max Temp (°C)")]
        public double MaxTemp { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }  // Running / Stopped / Maintenance / Fault

        public static readonly string[] Statuses = { "Running", "Stopped", "Maintenance", "Fault" };
    }
}
