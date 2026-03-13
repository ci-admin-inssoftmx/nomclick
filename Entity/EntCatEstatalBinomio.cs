using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntCatEstatalBinomio
    {
        public int IdCatEstatalBinomio { get; set; }

        public string DescCatEstatalBinomio { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }

        public EntCatTerritorio Territorio { get; set; }
    }
}
