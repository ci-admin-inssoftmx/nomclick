using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAccesoSubModulosRol
    {
        public int IdAccesoSubModuloRol { get; set; }
        public EntSubModulos SubModulo { get; set; }
        public bool AccesoSubModulo { get; set; }
        public EntRoles Rol { get; set; }
    }
}
