using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRespuestasPreguntasHistoriaClinica
    {
        public int IdRespuesta { get; set; }
        public EntPreguntasSeccionHistoriaClinica PreguntaSeccion { get; set; }
        public string DetalleRespuesta { get; set; }
        public EntHistoriaClinica HistoriaClinica { get; set; }

    }
}
