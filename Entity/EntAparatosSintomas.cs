using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAparatosSintomas
    {
        public int IdAparatoSistema { get; set; }
        public EntCatSignosySintomas CatAparatoSistema { get; set; }
        public string SignoSintoma { get; set; }
        public string TiempoEvolucion { get; set; }
        public string Observaciones { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

    }
}
