using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusLesionesDeportivas
    {

        public int InsertLesionDeportiva(EntLesionesDeportivas EntLesion)
        {
            int insertDatalle = new DatLesionesDeportivas().InsertLesionDeportiva(EntLesion);
            return insertDatalle;
        }
        public int updateLesionDeportiva1(EntLesionesDeportivas EntLesion)
        {

            int insertDatalle = new DatLesionesDeportivas().UpdateLesionDeportiva(EntLesion);
            return insertDatalle;


        }

        public EntLesionesDeportivas LesionDeportiva(EntLesionesDeportivas EntLesion)
        {
            EntLesionesDeportivas LesionDeportiva = new DatLesionesDeportivas().LesionesDeportivas(EntLesion);
            return LesionDeportiva;
        }

        public EntLesionesDeportivas EntLesionesDeportivas(int IdEmpleado, string Fecha)
        {
            EntLesionesDeportivas LesionDeportiva = new DatLesionesDeportivas().EntLesionesDeportivasEmpleado(IdEmpleado, Fecha);
            return LesionDeportiva;
        }


    }
}
