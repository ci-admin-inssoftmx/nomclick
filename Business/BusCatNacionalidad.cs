using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCatNacionalidad
    {
        public List<EntCatNacionalidades> ObtenerCatNacionalidades()
        {
            List<EntCatNacionalidades> LstCatNacionalidades = new DatCatNacionalidades().GetListNacionalidad();
            return LstCatNacionalidades;
        }
    }
}
