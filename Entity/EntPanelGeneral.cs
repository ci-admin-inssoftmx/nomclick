using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPanelGeneral
    {
        public enum TipoEstadistica
        {
            IDENTIFICACION_ENVIO,
            IDENTIFICACION_SEGUIMIENTO,
            ANALISIS_CONTROL,
            ANALISIS_PREVENCION,
            PREVENCIONPROMOVER_ENVIO,
            PREVENCIONPROMOVER_SEGUIMIENTO,
            CATEGORIAS_RIESGO,
            BUZON_QUEJAS,
            BUZON_DENUNCIAS
        }
        public int idEmpresa { get; set; }

        public int idCentroDeTrabajo { get; set; }

        public int idEvaluacion { get; set; }

        public int idAlcance { get; set; }

        public int totalTrabajadores { get; set; }

        public int totalTrabajadoresM { get; set; }

        public int totalTrabajadoresF { get; set; }

        public int totalTrabajadoresAvanceM { get; set; }

        public int totalTrabajadoresAvanceF { get; set; }

        public int totalTrabajadoresAvanceA { get; set; }

        public double porcentajeAvance { get; set; }

        public TipoEstadistica tipoEstadistica { get; set; }

        public List<EntInfoPromedio> promediosDominios { get; set; }

        public List<EntInfoPromedio> promediosCategorias { get; set; }

        public EntInfoPromedio promedioCalificacionFinal { get; set; }
        public int idGuia { get; set; }
    }
}
