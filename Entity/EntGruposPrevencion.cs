using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntGruposPrevencion
    {
        public int idEvento { get; set; }
        public int idGrupo { get; set; }
        public string nombreGrupo { get; set; }
        public string fechaEvento { get; set; }
        public string horaInicio { get; set; }
        public string horaFin { get; set; }
        public List<EntEmpleado> trabajadores { get; set; }
        public int cupo { get; set; }
        public string duracion { get; set; }

    }
}
