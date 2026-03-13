using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatAreaDeSalud
    {
        public int IdCatAreaSalud { get; set; }

        public string DescCatAreaSalud { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }
    }
}
