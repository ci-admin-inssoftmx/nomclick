using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAccesoModulosEmpresa
    {
        public int IdAccesoModuloEmpresa { get; set; }
        public EntModulos Modulo { get; set; }
        public bool AccesoModulo { get; set; }
        public EntEmpresas Empresa { get; set; }

    }
}
