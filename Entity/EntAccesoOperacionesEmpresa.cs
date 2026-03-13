using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAccesoOperacionesEmpresa
    {
        public int IdAccesoOperacionesEmpresa { get; set; }
        public EntSubModulos SubModulo { get; set; }
        public bool Alta { get; set; }
        public bool Baja { get; set; }
        public bool Consulta { get; set; }
        public bool Modificacion { get; set; }
        public bool Envio { get; set; }
        public bool Seguimiento { get; set; }
        public bool Diagnostico { get; set; }
        public bool Cuestionario { get; set; }
        public EntEmpresas Empresa { get; set; }
    }
}
