using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntPreguntasSeccionHistoriaClinica
    {
           public int  IdPreguntaSeccion { get; set; }
           public EntSeccionesHistoriaClinica  Seccion { get; set; }
           public string  DescPreguntaSeccion { get; set; }

    }
}
