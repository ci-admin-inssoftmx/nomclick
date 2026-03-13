using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEncuestaEstiloDeVida
    {
        public int IdEstiloDeVida { get; set; }

        public EntEmpleado Empleado { get; set; }

        public string FechaAplicacion { get; set; }

        public int TipoRiesgoEstiloDeVida { get; set; }

        public decimal Calificacion { get; set; }

        public EntEmpleado Medico { get; set; }

        private string tipoRiesgoEstiloDeVidaDesc;

        public string TipoRiesgoEstiloDeVidaDesc
        {
            get
            {
                switch (TipoRiesgoEstiloDeVida)
                {
                    case 0:
                        return "Alto";
                    case 1:
                        return "Medio";
                    case 2:
                        return "Bajo";
                    default:
                        return string.Empty;
                }
            }
            set { tipoRiesgoEstiloDeVidaDesc = value; }
        }

        
    }
}
