using com.inssoftmx.Entity;
using com.inssoftmx.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusRespuestasPreguntasHistoriaClinica
    {
        public List<EntRespuestasPreguntasHistoriaClinica> GetRespuestasPreguntasHistoriaClinica(int IdHistoriaClinica) {
            List<EntRespuestasPreguntasHistoriaClinica> RespuestasPreguntasHistoriaClinica = new DatRespuestasPreguntasHistoriaClinica().GetRespuestasPreguntasHistoriaClinica(IdHistoriaClinica);
            return RespuestasPreguntasHistoriaClinica;

        }
    }
}
