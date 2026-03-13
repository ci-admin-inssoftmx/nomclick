using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatNivelesEmpresa
    {
        public int IdCatNivel { get; set; }

        public string DescCatNivel { get; set; }

        public EntNivelesEmpresa NivelEmpresa { get; set; }

        public int IdCatNivelPadre { get; set; }

        public int Estatus { get; set; }
    }
}
