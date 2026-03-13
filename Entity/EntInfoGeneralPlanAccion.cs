using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntInfoGeneralPlanAccion
    {
        public int idPlanAccion { set; get; }
        public string planAccion { set; get; }
        public string tipoPlan { set; get; }
        public string alcance { set; get; }
        public int accionesRecomendadas { set; get; }
        public int accionesIniciadas { set; get; }
        public int accionesProceso { set; get; }
        public int accionesFinalizadas { set; get; }

    }
}
