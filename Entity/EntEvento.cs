using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEvento
    {
        public int idEvento { get; set; }
        public string nombre { get; set; }
        public int idGrupoEvento { get; set; }
        public int idEvaluacion { get; set; }
        public int idEmpresa { get; set; }
        public string idClaveEvento { get; set; }
        public int idAsignacion { get; set; }
        public string asignacion { get; set; }
        public string evento { get; set; }
        public string sede { get; set; }
        public int tipoFormato { get; set; }
        public int idFormato { get; set; }
        public string formato { get; set; }
        public string fechaInicio { get; set; }
        public string fechaVigencia { get; set; }
        public string fechaCreacion { get; set; }
        public int idPlanPreventivo { get; set; }
        public string planPreventivo { get; set; }
        public int tipoAsignacion { get; set; }
        public string comentarios { get; set; }
        public int idCentroDeTrabajo { get; set; }
        public int tipoAccion { get; set; }
        public int idCategoria { get; set; }
        public int idDominio { get; set; }
        public int idDimension { get; set; }
        public string tipoAccionDesc { get; set; }
        public int idEmpleado { get; set; }
        public List<EntEmpleado> empleados { get; set; }
        public string nombreEmpleado { get; set; }
        public int tieneArchivos { get; set; }
        public List<EntGruposPrevencion> grupos { get; set;}
        public string desCategoria { get; set; }
        public string desDominio { get; set; }
        public string desDimension { get; set; }

        public string nombreArchivoMaterial { get; set; }
        public string nombreArchivoEvidencia { get; set; }
        public int confirmoAsistencia { get; set; }
        public int cumplioEvento { get; set; }

        public string comentarioEvaluacion { get; set; }
        public string nombreEvidenciaTrabajador { get; set; }
        public int idPlanDeAccion { get; set; }
        public int idRecomendacion { get; set; }
        public string tipoRecomendacion { get; set; }
        public int idNivelPrioridad { get; set; }
        public string desNivelRiesgo { get; set; }
        public string descClasificacion { get; set; }
        public string descEstatusEvento { get; set; }
    }
}
