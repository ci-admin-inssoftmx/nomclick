using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
  public  class BusIncapacidades
    {
        public List<EntCatIncapacidades> lstBusCatIncapacidades()
        {
            List<EntCatIncapacidades> Incap = new DatIncapacidades().lstCatIncapacidades();
            return Incap;
        }
       
        public int InsertIncapacidades(List<EntIncapacidades> Incapaciadades)
        {


            int Insert = new DatIncapacidades().InsertIncapacidad(Incapaciadades);
            return Insert;
        }

        public int UpdateIncapacidades(List<EntIncapacidades> Incapaciadades, int IdEmpleado, string Fecha)
        {
            int Insert = new DatIncapacidades().UpdateIncapacidad(Incapaciadades, IdEmpleado,Fecha);
            return Insert;
        }

        public List<EntIncapacidades> BusqudaIncapacidad(int IdEmpleado, string fecha,string  IdCatIncapacidad)
        {
            List<EntIncapacidades> entIncap = new DatIncapacidades().lstIncapacidades(IdEmpleado, fecha, IdCatIncapacidad);
            return entIncap;
        }
        public int InsertIncapacidadesDetalle(List<EntIncapacidadDetalle> incapDetalle)
        {
            try
            {
                int insertDatalle = new DatIncapacidades().InsertIncapacidadDetalle(incapDetalle);
                return insertDatalle;
            }
            catch (Exception)
            {

                throw;
            }
          
        }
        public int UpdateIncapacidadesDetalle(List<EntIncapacidadDetalle> incapDetalle,int IdEmpleado,string Fecha)
        {
            int insertDatalle = new DatIncapacidades().UpdateIncapacidadDetalle(incapDetalle, IdEmpleado,Fecha);
            return insertDatalle;
        }

        public List<EntIncapacidadDetalle> BusqudaIncapacidadDetalle(int IdEmpleado, string fecha, string  IdCatIncapacidad)
        {
            List<EntIncapacidadDetalle> entIncap = new DatIncapacidades().lstIncapacidadesDetalle(IdEmpleado, fecha, IdCatIncapacidad);
            return entIncap;
        }
        

        public int DeleteIncapcidadesPorFecha(int IdEmpleado, string Fecha)
        {
            int insertDatalle = new DatIncapacidades().DeleteHistoriaPorFechaDetalle(IdEmpleado, Fecha);         
             insertDatalle = new DatIncapacidades().DeleteHistoriaPorFecha(IdEmpleado, Fecha);
            return insertDatalle;
        }
    }
}
