using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntCatRegionPlanta
    {
        public int IdCatRegionPlanta { get; set; }

        public string DescCatRegionPlanta { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }
        public EntCatEstatalBinomio EstatalBinomio { get; set; }
    }
}
