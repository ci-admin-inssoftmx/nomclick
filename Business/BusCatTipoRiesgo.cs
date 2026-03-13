using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;


namespace com.inssoftmx.Business
{
    public class BusCatTipoRiesgo
    {
        public List<EntCatTipoRiesgo> GetCatTipoFiltroPlanFisico()
        {
            List<EntCatTipoRiesgo> ListTipoRiesgo = new DatCatTipoRiesgo().GetCatTipoRiesgo();
            return ListTipoRiesgo;
        }
    }
}
