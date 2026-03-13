using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusCatTipoFiltroPlanFisico
    {
        public List<EntCatTipoFiltroPlanFisico> GetCatTipoFiltroPlanFisico() {
            List<EntCatTipoFiltroPlanFisico> TipoDeFiltro = new DatCatTipoFiltroPlanFisico().GetCatTipoFiltroPlanFisico();
            return TipoDeFiltro;
        }
    }
}
