using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRespuestasEstiloDeVida
    {
        public int IdRepuesta { get; set; }

        public EntCatPreguntasEstiloDeVida Pregunta { get; set; }

        public EntCatRespuestasEstiloDeVida Respuesta { get; set; }

        public int TipoRiesgo { get; set; }

        public EntEncuestaEstiloDeVida EstiloVida { get; set; }

        public string DescRespuesta { get; set; }

        public string Estatura { get; set; }

        public string Peso { get; set; }

        public string IMC { get; set; }

        private string tipoRiesgoImcDesc;

        public string TipoRiesgoImc
        {
            get
            {
                if (Convert.ToDecimal(IMC) >= 30)
                {
                    tipoRiesgoImcDesc = "Obesidad";
                }
                if (Convert.ToDecimal(IMC) >= 25 && Convert.ToDecimal(IMC) < 30)
                {
                    tipoRiesgoImcDesc = "Sobrepeso";
                }
                if (Convert.ToDecimal(IMC) > Convert.ToDecimal(15.5) && Convert.ToDecimal(IMC) < 25)
                {
                    tipoRiesgoImcDesc = "Peso normal";
                }
                if (Convert.ToDecimal(IMC) <= Convert.ToDecimal(15.5))
                {
                    tipoRiesgoImcDesc = "Peso bajo";
                }
                return tipoRiesgoImcDesc;
            }
            set { tipoRiesgoImcDesc = value; }
        }

    }
}
