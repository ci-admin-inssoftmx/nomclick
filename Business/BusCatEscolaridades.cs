using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCatEscolaridades
    {
        public List<EntCatEscolaridades> ObtenerCatEscolaridades()
        {
            List<EntCatEscolaridades> LstCatEscolaridades = new DatCatEscolaridades().GetListEscolaridad();
            return LstCatEscolaridades;
        }
    }
}
