using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAgentesExposicion
    {
        public int IdAgente { get; set; }
        public EntCatAgentesExposicionDet CatAgenteDetalle { get; set; }
        public bool ExposicionAgente { get; set; }
        public string TiempoExposicionAgente { get; set; }
        public bool UsoEpp { get; set; }
        public bool VigilanciaMedica { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

        public int IdHistoriaClinica { get; set; }
    }
}
