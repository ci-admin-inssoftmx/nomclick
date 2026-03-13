using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusTipoReto
    {
        public List<EntTipoReto> ObtenerEntTipoReto()
        {
            List<EntTipoReto> LstTipoReto = new DatTipoReto().GetListTipoReto();
            return LstTipoReto;
        }
    }
}
