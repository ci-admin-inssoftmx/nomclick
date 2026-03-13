using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEnvioEvaluacion
    {
        public int idEnvio { get; set; }
        public EntEvaluacion evaluacion { get; set; }
        public string estatus { get; set; }
        public int estatusAviso { get; set; }
        public int estatusInstrucciones { get; set; }
        public DateTime fechaHoraResolucion { get; set; }
        public string fechaResolucion;
        public string FechaResolucion
        {
            get { return fechaResolucion; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    fechaResolucion = null;
                }
                else
                {
                    fechaResolucion = Convert.ToDateTime(value).ToString("yyyy-MM-dd");
                }

            }

        }

    }
}