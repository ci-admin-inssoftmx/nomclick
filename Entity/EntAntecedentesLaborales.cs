using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAntecedentesLaborales
    {
        public int IdAntecedenteLaboral { get; set; }
        public int IdEmpleado { get; set; }
        public string EmpresaAntecedenteLaboral { get; set; }
        public string PuestoEmpresaAntecedenteLaboral { get; set; }
        public string DuracionPustoAntecedenteLaboral { get; set; }
        public string AntecedenteRTEP { get; set; }
        public string ProductoLaboral { get; set; }
        public string AgenteExposicion { get; set; }
        public string AccidentesLaborales { get; set; }
    }
}
