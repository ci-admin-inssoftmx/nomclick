using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntExploracionFisicaOjos
    {
        public int IdExploracionFisicaOjos { get; set; }
        public EntCatExploracionFisicaOjos ExploracionOjos { get; set; }
        public string Miopia { get; set; }
        public string SinLentes { get; set; }
        public string Corregido { get; set; }
        public string CampoVisual { get; set; }
        public string Vcromatica { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

    }
}
