using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRecomencionesPlanAccion
    {
        public int idPlanAccion { set; get; }
        public int idEmpleado { set; get; }
       
        /// <summary>
        /// id de la recomendacion
        /// </summary>
        public int idPlanAccionRecomendacion { set; get; }

        /// <summary>
        /// Si viene de categoría o dominio.
        /// </summary>
        public string tipoRecomendacion { set; get; }

        /// <summary>
        /// Para nivel 1 y2 es "Recomendació"
        /// Para el nivel 3 es  accion "Evento"
        /// </summary>
        public string accion { set; get; }


        /// <summary>
        /// Campo en Pantalla:
        /// Descripcion de la recomendación.
        /// Para la pantalla es la columna Accion(Evento/recomendacion)
        /// </summary>
        public string descRecomendacion { set; get; }

        /// <summary>
        /// Id nivel de Prioridad
        /// 1.-Organizacional
        /// 2.-Grupal
        /// 3.-Individual
        /// </summary>
        public int idNivelPrioridad { set; get; }
        /// <summary>
        /// Campo en Pantalla:
        /// Nivel
        /// </summary>
        public string descNivelPrioridad { set; get; }
        public string descEstatus { set; get; }
        /// <summary>
        /// Nace como "Pendiente" hasta que se realice.
        /// </summary>
        public string fechaRealizacion { set; get; }
        public string clasificacionPlan { set; get; }

        /// <summary>
        /// Muy alto, Alto, Medio, Bajo, Nulo
        /// </summary>
        public string desNivelRiesgo { set; get; }

        public string tipoDeAccion { set; get; }

        public string claveTipoEvento { set; get; }

        public string descTipoEvento { set; get; }

        public EntEmpleado empleado { set; get; }

        /// <summary>
        /// id del catalogo de recomendaciones tb_CatRecomendaciones
        /// </summary>
        public int idRecomendacionCatalogo { set; get; }

        /// <summary>
        /// Trabajadores asignados a la recomendación
        /// </summary>
        public List<EntEmpleado> trabajadoresAsignados { set; get; }

        public int idDominio { set; get; }
        public int idCategoria { set; get; }
    }

}
