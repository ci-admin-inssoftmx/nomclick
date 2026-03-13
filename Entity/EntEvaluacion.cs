using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEvaluacion
    {
        public int idEvaluacion { get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
        public int idEmpresa { get; set; }
        public int idCentroDeTrabajo { get; set; }
        public string estatus { get; set; }
        public int cicloEvaluacion{ get; set; }
        public List<EntGuiaReferencia> guiasRef { get; set; }
    }
}
