using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntInfoResumenEjecutivo
    {
        public EntEmpleado empleado { set; get; }
        public int idCicloEvaluacion { set; get; }
        public string descCicloEvaluacion { set; get; }

        public string descResultadoATS { set; get; }
        public string descResultadoFRP { set; get; }
        public string descripcionTipoFRP { set; get; }
        public string descripcionCatDominio { set; get; }
        public string calificacion { set; get; }
        public string fechaTerminacion { set; get; }
        public string descCentroDeTrabajo { set; get; }


    }
}
