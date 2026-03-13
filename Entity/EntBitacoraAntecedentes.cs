using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntBitacoraAntecedentes
    {
        public int IdBitacoraAntecedentesFamiliraes { get; set; }

        public EntEmpleado staff { get; set; }

        public EntEmpleado Empleado { get; set; }

        public DateTime Fecha { get; set; }
    }
}
