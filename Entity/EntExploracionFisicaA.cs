using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntExploracionFisicaA
    {
        public int IdExploracionFisicaA { get; set; }

        public decimal Peso { get; set; }

        public decimal Talla { get; set; }

        public string IMC { get; set; }
        public string TA { get; set; }
        public string FC { get; set; }
        public string FR { get; set; }
        public string Sao2 { get; set; }
        public string EvaluacionIshihara { get; set; }
        public string Temperatura { get; set; }
        public EntEmpleado Empleado { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

        public string FechaStr { get; set; }

        // Consulta Nutricional 
        public decimal PesoActual { get; set; }
        public decimal PesoMeta { get; set; }
        public decimal PesoMaximo { get; set; }
        public decimal PesoMinimo { get; set; }
        public decimal PesoIdeal { get; set; }
        public decimal Grasaporcentaje { get; set; }
        public decimal GrasaKg { get; set; }
        public decimal GrasaViceral { get; set; }
        public decimal Musculoporcentaje { get; set; }
        public decimal MusculoKg { get; set; }
        public decimal CincunferenciaCintura { get; set; }
        public decimal CincunferenciaCadera { get; set; }
        public decimal IndeciceCinturaCadera { get; set; }
        public string MetasyObjetivos { get; set; }
    }
}
