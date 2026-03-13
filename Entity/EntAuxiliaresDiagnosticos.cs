using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAuxiliaresDiagnosticos
    {

        public int IdAuxiliaresDiagnosticos { get; set; }
        public EntCatAuxiliaresDiagnosticos AuxDiagnostico { get; set; }
        public string Normal { get; set; }
        public string Hallazgos { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
