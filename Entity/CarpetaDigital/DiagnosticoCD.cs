using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class DiagnosticoCD
    {
        public ContadorFMCD candidatos { get; set; }
        public ContadorFMCD noCandidatos { get; set; }
        public ContadorFMCD sinResponder { get; set; }
        public List<CategoriaCD> categorias { get; set; }
        public double? calificacionFinal { get; set; }
        public string nivelRiesgoFinal { get; set; }
    }
}
