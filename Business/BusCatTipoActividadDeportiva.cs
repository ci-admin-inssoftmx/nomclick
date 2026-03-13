using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusCatTipoActividadDeportiva
    {
        public List<EntCatTipoActividadDeportiva> GetActividadesDeportivas() {
            List<EntCatTipoActividadDeportiva> ActividadesDeportivas = new DatCatTipoActividadDeportiva().GetActividadesDeportivas();
            return ActividadesDeportivas;
        }


    }
}
