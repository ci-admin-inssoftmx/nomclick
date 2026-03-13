using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class InfoCarpetaDigital
    {
        public string alcance { get; set; }
        public EmpresaCD empresa { get; set; }
        public SubEmpresaCD subempresa { get; set; }
        public List<InfoCentrosTrabajoCD> infoCentrosTrabajo { get; set; }
    }
}
