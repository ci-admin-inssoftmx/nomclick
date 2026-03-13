using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntLicenciamiento
    {
        public int idEmpresa { get; set; }
        public string descEmpresa { get; set; }
        public string descSubEmpresa { get; set; }
        public int estatus { get; set; }
        public string descEstatus { get; set; }
        public int idGrupo { get; set; }
        public string clave { get; set; }
        public bool esBajoDemanda { get; set; }
        public int licenciasAsignadas { get; set; }
        public int licenciasEnUso { get; set; }
        public int idCentroDeTrabajo { get; set; }
        public string nombreCentroDeTrabajo { get; set; }
    }
}
