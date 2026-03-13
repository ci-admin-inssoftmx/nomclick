using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPreguntasFrecuentes
    {
        public int idPreguntaFrecuente   { get; set; }

        public int idTema { get; set; }

        public string pregunta { get; set; }

        public string respuesta { get; set; }
        public int idRol { get; set; }

    }
}
