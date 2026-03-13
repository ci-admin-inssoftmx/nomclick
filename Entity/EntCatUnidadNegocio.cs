using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntCatUnidadNegocio
    {
        public int IdCatUnidadNegocio { get; set; }

        public string DescCatUnidadNegocio { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int IdEstatus { get; set; }
        public EntCatLugaresTrabajo LugarTrabajo { get; set; }


    }
}
