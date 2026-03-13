using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class CiclosEvaluacionCD
    {
        public string cicloEvaluacion { get; set; }
        public string fechaInicio { get; set; }
        public string fechaFin { get; set; }
        public string estatus { get; set; }
        public string usuarioRegistro { get; set; }
        public List<GuiasCD> guias { get; set; }
        public List<object> trabajadores { get; set; }
        public int totalTrabajadoresEvaluados { get; set; }
    }
}
