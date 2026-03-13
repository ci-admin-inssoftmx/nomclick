using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntIncapacidadDetalle
    {
        public int IdIncapacidadDet { get; set; }
        public EntIncapacidades Incapacidad { get; set; }
        public string Diagnostico { get; set; }
        public string IPP_IPT_Invalidez { get; set; }
        public string Año { get; set; }
        public string Duracion { get; set; }
        public string DescEvolucion { get; set; }

    }
}
