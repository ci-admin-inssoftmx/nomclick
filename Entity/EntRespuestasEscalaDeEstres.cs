using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRespuestasEscalaDeEstres
    {
        public int IdRespuesta { get; set; }

        public EntCatPreguntasEscalaDeEstres Pregunta { get; set; }

        public EntCatRespuestasEscalaDeEstres Respuesta { get; set; }

        public EntEncuestaEscalaDeEstres EscalaEstres { get; set; }

    }
}
