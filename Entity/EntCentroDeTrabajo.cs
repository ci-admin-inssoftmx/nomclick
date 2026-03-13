using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCentroDeTrabajo
    {
        public int idCentroDeTrabajo { get; set; }
        public int estatus { get; set; }
        public String nombre { get; set; }
        public String responsable { get; set; }
        public String calle { get; set; }
        public String numeroExterior { get; set; }
        public String numeroInterior { get; set; }
        public String telefono { get; set; }
        public EntCodigosPostales infoCP { get; set; }
        public EntEmpresas infoEmpresa { get; set; }
        public int idNivel { get; set; }
        public List<EntNivel> niveles { get; set; }
        public String area { get; set; }
        public int idEmpresa { get; set;  }

        public bool enSesion { get; set; }

        public string jerarquiaCT { get; set; }
    }
}
