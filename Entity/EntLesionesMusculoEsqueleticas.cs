using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntLesionesMusculoEsqueleticas
    {
        public int IdLesionesMusculoEsqueleticas { get; set; }
        public int PadeceLesiones { get; set; }
        public string Observaciones { get; set; }
        public string Secuelas { get; set; }
        
        public EntCatLesionesMusculoEsqueleticas TipoLesiones { get; set; }
        public int IdEmpleado { get; set; }

        public DateTime Fecha { get; set; }

    }
}
