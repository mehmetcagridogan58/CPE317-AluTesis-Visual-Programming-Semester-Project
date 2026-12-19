using System.ComponentModel;

namespace AluminyumTesisi.Models
{
    public class MachinePermission
    {
        [Browsable(false)]
        public int MachineId { get; set; }

        [DisplayName("Machine Code")]
        public string MachineCode { get; set; }

        [DisplayName("Machine Name")]
        public string MachineName { get; set; }

        [DisplayName("Status")]
        public string MachineStatus { get; set; }

        [DisplayName("Access")]
        public bool HasAccess { get; set; }

        [DisplayName("Chart Access")]
        public bool CanViewChart { get; set; }
    }
}