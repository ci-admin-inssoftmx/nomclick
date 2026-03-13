using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntNivelesEmpresa
    {
        public int IdNivel { get; set; }
        public string DescNivel { get; set; }
        public int IdNivelPadre { get; set; }
        public  EntEmpresas Empresa { get; set; }
        public int Estatus { get; set; }
    }
}
