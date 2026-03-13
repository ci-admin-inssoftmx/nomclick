using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatLesionesMusculoEsqueleticas
    {
        public int IdTipoLesion { get; set; }
        public bool Deporte { get; set; }
        public bool Hogar { get; set; }
        public bool Trabajo { get; set; }
        public bool Viapublica { get; set; }
        public int IdEmpleado { get; set; }

        public DateTime Fecha { get; set; }
    }
}
