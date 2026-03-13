using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntCatAuxiliaresDiagnosticos
    {
        public int IdCatAuxDiagnostico { get; set; }
        public string DescCatAuxDiagnostico { get; set; }
        public EntTipoAuxiliaresDiagnosticos TipoAuxiliares { get; set; }
    }
}
