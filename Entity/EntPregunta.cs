using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPregunta
    {
        public int idPregunta { get; set; }
        public int noPregunta { get; set; }
        public string pregunta { get; set; }
        public List<EntOpcion> opciones { get; set; }
        public int idOpcionRespuesta { get; set; }
    }
}
