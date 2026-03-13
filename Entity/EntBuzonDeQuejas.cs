using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntBuzonDeQuejas
    {
        public DateTime fechaAltaQueja { set; get; }
        public string fechaAltaQuejaStr { set; get; }
        public DateTime fechaInicioHechos { set; get; }
        public string fechaInicioHechosStr { set; get; }
        public DateTime fechaFinHechos { set; get; }
        public string fechaFinHechosStr { set; get; }
        public string ticket { set; get; }
        public int idEmpleado { set; get; }
        public string comoSeDioCuenta { set; get; }
        public string personasInvlucradas { set; get; }
        public string dondeSucedieronHechos { set; get; }
        public string direccionHechos { set; get; }
        public string descripcionOcurrido { set; get; }
        public string archivoEvidenciaStr { set; get; }
        public EntClasificacionDenuncia entClasificacionDenuncia { set; get; }
        public string estatus { set; get; }
        public EntEmpleado  entEmpleado { set; get; }
        public List<EntSeguimientoQueja> listSeguimiento { set; get; }
        public List<EntSeguimientoQueja> listArchivoTicket { set; get; }

    }
}
