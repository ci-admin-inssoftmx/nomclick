using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusCatRegionPlanta
    {
        public List<EntCatRegionPlanta> ObtenerEntCatRegionPlanta(int idEstatal,int idEmpresa)
        {
            List<EntCatRegionPlanta> LstCatEstadoCivil = new DatCatRegionPlanta().GetListRegionPlanta(idEstatal,idEmpresa);
            return LstCatEstadoCivil;
        }

        
    }
}
