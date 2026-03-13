using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPlanDeAccion
    {
        public int idPlanDeAccion { set; get; }
        public int idEmpresa { set; get; }
        public int idCentroDeTrabajo { set; get; }
        public int idEvaluacion { set; get; }

        /// <summary>
        /// tipoDeOpcion
        /// Opción eligida en la pantalla plan de acción:
        /// 1.-Crear NUEVO Plan de Acción.
        /// 2.-Crear COMPLEMENTO de Plan de Acción.
        /// </summary>
        public int tipoDeOpcionPlan { set; get; }

        public string descTipoDeOpcionPlan { set; get; }

        /// <summary>
        /// alcance elegido en la pantalla plan de acción:
        /// 1.-ats
        /// 2.-frp
        /// 3.-frp eo
        /// 4.-integral
        /// </summary>
        public int alcancePlanAccion { set; get; }
        public string codigoPlanAccion { set; get; }

        public string estatusPlan { set; get; }

        /// <summary>
        /// Recomendaciones generadas por la plataforma
        /// </summary>
        public List<EntRecomencionesPlanAccion> listaDeRecomendaciones;

        public string mensaje { set; get; }
    }
}
