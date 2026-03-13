using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity.CarpetaDigital
{
    public class DominioCD
    {
        public int idDominio { get; set; }
        public string descripcion { get; set; }
        public double calificacion { get; set; }
        public string nivelRiesgo { get; set; }
        public List<EstadisticaCD> estadistica { get; set; }
    }
}
