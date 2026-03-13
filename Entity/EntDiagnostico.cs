using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntDiagnostico
    {
        public EntEmpleado empleado { get; set; }
        public string resultadoATS { get; set; }
        public string resultadoFRP { get; set; }
        public string diagnostico { get; set; }
        public string evidenciaATS { get; set; }
        public string evidenciaFRP { get; set; }
        
    }
}
