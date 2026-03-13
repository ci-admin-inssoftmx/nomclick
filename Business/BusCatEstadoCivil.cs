using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCatEstadoCivil
    {
        public List<EntCatEstadoCivil> ObtenerEntCatEstadoCivil()
        {
            List<EntCatEstadoCivil> LstCatEstadoCivil = new DatCatEstadoCivil().GetListEstadoCivil();
            return LstCatEstadoCivil;
        }
    }
}
