using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatAgentesExposicionDet
    {
        public int IdCatAgenteDet { get; set; }
        public string DesCatAgenteDet { get; set; }
        public EntCatAgentesExposicion CatAgente { get; set; }

    }
}
