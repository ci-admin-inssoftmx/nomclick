using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class InfoCentrosTrabajoCD
    {
        public CentroTrabajoCD centroTrabajo { get; set; }
        public ContadorFMCD totalTrabajadores { get; set; }
        public List<CiclosEvaluacionCD> ciclosEvaluacion { get; set; }
    }
}
