using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusCatUnidadNegocio
    {
        public List<EntCatUnidadNegocio> ObtenerEntCatUnidadNegocio(int idLugar,int idEmpresa)
        {
            List<EntCatUnidadNegocio> LstCatEstadoCivil = new DatCatUnidadNegocio().GetListUnidadNegocio(idLugar, idEmpresa);
            return LstCatEstadoCivil;
        }

        
    }
}
