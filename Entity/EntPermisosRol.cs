using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPermisosRol
    {
        public int rol { get; set; }
        public int tipoUsuarioPermitido { get; set; }
        public List<int> rolesPermitidos { get; set; }
    }
}
