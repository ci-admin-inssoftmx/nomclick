using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntHistoriaClinica
    {
        public int IdHistoriaClinica { get; set; }
        public string IdEmpleado { get; set; }
        public DateTime FechaHistoriaClinica
        {
            get { return fechaHistoriaClinica; }
            set
            {
                if (value.ToString() == "")
                    throw new ApplicationException("Fecha es obligatorio");
                fechaHistoriaClinica = value;
            }
        }

        private DateTime fechaHistoriaClinica;

        public EntHistoriaClinicaTipos TipoHistoriaClinica { get; set; }
        public EntEmpleado Staff { get; set; }
        public string FechaString { get; set; }

        public int IdTerminaHistoria { get; set; }
        public string DescTerminaHistoria { get; set; }

        public string DescripcionResultado {get; set;}
    }
}