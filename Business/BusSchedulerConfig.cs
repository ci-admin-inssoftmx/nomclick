using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusSchedulerConfig
    {
        public EntSchedulerConfig GetDatosCorreo(int IdEmpresa, int IdCatTipoCorreo)
        {
            EntSchedulerConfig SchedulerConfig = new DatSchedulerConfig().GetDatosCorreo(IdEmpresa, IdCatTipoCorreo);
            return SchedulerConfig;
        }
    }
}
