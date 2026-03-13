using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public  class EntExploracionFisicaB
    {
        public int IdExploracionFisicaB { get; set; }
        public EntCatExploracionFisicas ExplaracionB { get; set; }
        public string Hallazgos { get; set; }
        public  string Observaciones { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

    }
}
