using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntCatDivision
    {
        public int IdCatDivision{ get; set; }

        public string DescCatDivision { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }

        public EntCatAreaDeSalud AreaSalud { get; set; }

    }
}
