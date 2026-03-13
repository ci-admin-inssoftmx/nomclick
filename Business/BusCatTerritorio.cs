using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
  public  class BusCatTerritorio
    {
        public List<EntCatTerritorio> ObtenerEntCatTerritorio(int idDivision,int idEmpresa)
        {
            List<EntCatTerritorio> LstCatEstadoCivil = new DatCatTerritorio().GetListTerritorio(idDivision, idEmpresa);
            return LstCatEstadoCivil;
        }    
    }
}
