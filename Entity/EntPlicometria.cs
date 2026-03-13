using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntPlicometria
    {
        public int IdPlicometria { get; set; }
        public EntEmpleado Empleado { get; set; }
        public DateTime FechaPlicometria { get; set; }
        public decimal PliegueSubescapular { get; set; }
        public decimal PliegueTriceps { get; set; }
        public decimal PliegueBiceps { get; set; }
        public decimal Plieguesupraileaco { get; set; }
        public decimal MetabolismoBasal { get; set; }
        public string ObservacionesPlicometria { get; set; }


    }
}
