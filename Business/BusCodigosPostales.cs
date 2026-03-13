using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCodigosPostales : BusAbstracta
    {
        public List<EntCodigosPostales> ObtenerColonias(string CodigoPostal)
        {
            List<EntCodigosPostales> LstCodigosPostales = new DatCodigosPostales().GetColonias(CodigoPostal);
            return LstCodigosPostales;
        }

        public EntCodigosPostales ObtenerDireccion(string CodigoPostal, string IdColonia)
        {
            EntCodigosPostales entCodigoPostal = new DatCodigosPostales().GetDireccion(CodigoPostal, IdColonia);
            return entCodigoPostal;
        }

        public int ObtenerIdCodigoPostal(string CodigoPostal, string IdColonia)
        {
            int IdCodigoPostal = new DatCodigosPostales().ObtenerIdcodigoPostal(CodigoPostal, IdColonia);
            return IdCodigoPostal;
        }
    }
}
