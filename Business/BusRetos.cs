using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{

    public class BusRetos
    {

        public int AgreagarReto(EntRetos e)
        {
            int LineaAfectada = new DatRetos().AgregarReto(e);

            return LineaAfectada;
         
        }
        public List<EntRetos> ObtenerListaRetos(string Estatus,int IdEmpresa)
        {
            List<EntRetos> LstRetos = new DatRetos().GetListReto(Estatus,IdEmpresa);
           
            return LstRetos;
        }
        public List<EntEmpleadoReto> ObtenerParticipantesReto(int IdReto)
        {
            List<EntEmpleadoReto> LstParticipanteRetos = new DatRetos().ObtenerParticipantesRetoLista(IdReto);
            return LstParticipanteRetos;
        }
        public int BajaLogicaRetos(int IdReto)
        {
            int LineasAfectadas = new DatRetos().DeleteReto(IdReto);
            if (LineasAfectadas == 0)
                throw new ApplicationException("Ocurrió un error al dar de baja el registro");
            return LineasAfectadas;
        }
   
        public EntRetos ObtenerRetoCosultaPorId(int IdReto)
        {
            EntRetos entReto = new DatRetos().ObtenerEntRetoPorId(IdReto);
            return entReto;
        }
        public int ModificarReto(EntRetos Reto)
        {

            int LineasAfectadas = new DatRetos().ModificarReto(Reto);
           
            return LineasAfectadas;
        }
        public int ModificarRetoEstatus(EntRetos Reto, int IdEmpresa)
        {
           int LineasAfectadas =  new DatRetos().ModificarRetoEstaus(Reto, IdEmpresa);
           return LineasAfectadas;
        }
   
    }
}
