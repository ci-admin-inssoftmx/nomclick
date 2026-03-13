using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusCatDivision
    {
        public List<EntCatDivision> ObtenerEntCatDivision(int idAreaSalud,int idEmpresa)
        {
            List<EntCatDivision> LstCatEstadoCivil = new DatCatDivision().GetListDivision(idAreaSalud, idEmpresa);
            return LstCatEstadoCivil;
        }

    }
}
