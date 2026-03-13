using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCatLugarTrabajo
    {
        public List<EntCatLugaresTrabajo> ObtenerCatLugaresTrabajo(int idRegion,int idEmpresa)
        {
            List<EntCatLugaresTrabajo> LstCatLugaresTrabajo = new DatCatLugarTrabajo().GetListLugaresTrabajo(idRegion, idEmpresa);
            return LstCatLugaresTrabajo;
        }
    }
}
