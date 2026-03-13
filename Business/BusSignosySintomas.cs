using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusSignosySintomas
    {
        public List<EntCatSignosySintomas> ListadeSignos()
        {
            List<EntCatSignosySintomas> listaSintomas = new DatSignosySintomas().CatSignos();
            return listaSintomas;
        }

        public int InsertSintomas(List<EntAparatosSintomas> Sintomas)
        {
            try
            {
                int insertSin = new DatSignosySintomas().InsertSintomas(Sintomas);
                return insertSin;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public List<EntAparatosSintomas> LstdeSignos(int IdEmpleado,string Fecha)
        {
            List<EntAparatosSintomas> listaSintomas = new DatSignosySintomas().lstSignos(IdEmpleado,Fecha);
            return listaSintomas;
        }

        public int UpdateSintomas(List<EntAparatosSintomas> Sintomas)
        {
            int insertSin = new DatSignosySintomas().UpdateSintomas(Sintomas);
            return insertSin;
        }


    }
}
