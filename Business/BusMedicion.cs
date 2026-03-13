using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusMedicion
    {
        public int altaMedicion(EntMedicion newMedicion)
        {
            return new DatMedicion().altaMedicion(newMedicion);
        }

        public int actualizaMedicion(EntMedicion newMedicion)
        {
            return new DatMedicion().actualizaMedicion(newMedicion);
        }

        public List<EntMedicion> obtenerDatosMedicionesPorIdEmpleado(int idEmpleado)
        {
            return new DatMedicion().obtenerDatosMedicionesPorIdEmpleado(idEmpleado);
        }

        public EntMedicion obtenerDatosMedicionesPorIdMediciones(int idMedicion)
        {
            return new DatMedicion().obtenerDatosMedicionesPorIdMediciones(idMedicion);
        }

        public int existeMedicion(int idEmpleado, string fecha)
        {
            return new DatMedicion().existeMedicion(idEmpleado, fecha);
        }

    }
}
