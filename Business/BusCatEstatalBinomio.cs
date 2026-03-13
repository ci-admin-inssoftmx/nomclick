using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusCatEstatalBinomio
    {
        public List<EntCatEstatalBinomio> ObtenerEntCatEstatalBinomio(int idTerritorio,int idEmpresa)
        {
            List<EntCatEstatalBinomio> LstCatEstadoCivil = new DatCatEstatalBinomio().GetListEntCatEstatalBinomio(idTerritorio, idEmpresa);
            return LstCatEstadoCivil;
        }

        
    }
}
