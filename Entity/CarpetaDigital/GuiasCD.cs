using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class GuiasCD
    {
        public int idGuia { get; set; }
        public string decripcion { get; set; }
        public string descripcionAbrev { get; set; }
        public int totalTrabajadoresEvaluados { get; set; }
        public DiagnosticoCD diagnostico { get; set; }
    }
}
