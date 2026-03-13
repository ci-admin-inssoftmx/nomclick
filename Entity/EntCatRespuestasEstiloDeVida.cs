using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatRespuestasEstiloDeVida
    {
        public int IdCatRespuesta { get; set; }

        public string DescCatRespuesta { get; set; }

        public EntCatPreguntasEstiloDeVida PreguntasEstiloDeVida { get; set; }

        public int ValorRespuesta { get; set; }
    }
}
