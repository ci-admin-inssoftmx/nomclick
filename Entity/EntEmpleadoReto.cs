using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEmpleadoReto
    {
        public int IdEmpleadoReto { get; set; }
        public EntRetos Retos { get; set; }
        public int IdReto { get; set; }
        public EntEmpleado Empleado { get; set; }

        public int EstatusAcepto { get; set; }
        public DateTime FechaAcepto { get; set; }
        public string Nombre { get; set; }

    }
}
