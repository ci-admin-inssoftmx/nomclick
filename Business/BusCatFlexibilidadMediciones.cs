using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCatFlexibilidadMediciones
    {
        public List<EntCatFlexibilidadMediciones> ListCatFlexibildiadMediciones()
        {
            return new DatCatFlexibilidadMediciones().ListCatFlexibildiadMediciones();
        }

    }
}
