using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAccesoSubModulosEmpresa
    {
        public int IdAccesoSubModuloEmpresa { get; set; }
        public EntSubModulos SubModulo { get; set; }
        public bool AccesoSubModulo { get; set; }
        public EntEmpresas Empresa { get; set; }
    }
}
