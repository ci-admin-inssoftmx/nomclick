using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatTerritorio
    {
        public int IdCatTerritorio { get; set; }

        public string DescCatTerritorio { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }
        public EntCatDivision Division { get; set; }
    }
}
