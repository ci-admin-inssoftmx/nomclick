using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntConclusionesHistoriaClinica
    {
        public int IdConclusionesHistoriaClinica { get; set; }
        public string ConclusionEtimologico { get; set; }
        public string ConclusionNosologico { get; set; }
        public string ConclusionClinico { get; set; }
        public string ConclusionOtros { get; set; }
        public EntCaracteristicasCompatibilidadHistoriaClinica CaracteristicasCompatibilidad { get; set; }
        public EntCatResultadosCompatibilidadHistoriaClinica ResultadosCompatibilidadHistoriaClinica { get; set; }
        public EntCatGradoSalud GradoSalud { get; set; }   
        public EntCatGradoSaludPordiagnostico GradoSaludPorDiagnostico { get; set; }
        public string PronosticoVida { get; set; }
        public string PronosticoFuncion { get; set; }
        public string PronosticoTrabajo { get; set; }
        public string ObservacionesEspeciales { get; set; }
        public int IdEmpleado { get; set; }
        public string EntregaResultados1 { get; set; }
        public string EntregaResultados2 { get; set; }
        public string EntregaResultados3 { get; set; }
        public string EntregaResultados4 { get; set; }
        public string EntregaResultados5 { get; set; }
        public DateTime Fecha { get; set; }

        public string Comentario { get; set; }

        public int IdHistoriaClinica { get; set; }
    }
}
