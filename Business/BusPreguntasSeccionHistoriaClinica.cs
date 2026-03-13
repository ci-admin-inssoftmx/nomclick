using com.inssoftmx.Entity;
using com.inssoftmx.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusPreguntasSeccionHistoriaClinica
    {
        public List<EntPreguntasSeccionHistoriaClinica> GetPreguntasSeccionHistoriaClinica()
        {
            List<EntPreguntasSeccionHistoriaClinica> PreguntasSeccionHistoriaClinica  = new DatPreguntasSeccionHistoriaClinica().GetPreguntasSeccionHistoriaClinica();
            return PreguntasSeccionHistoriaClinica;
        }
    }
}
