using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatNivelPuesto
    {
        public int IdCatNivelPuesto { get; set; }

        public string DescCatNivelPuesto { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }

        public EntCatUnidadNegocio UnidadNegocio { get; set; }
    }
}
