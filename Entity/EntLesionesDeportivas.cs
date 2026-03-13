using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntLesionesDeportivas
    {
        public int IdLesionDeportiva { get; set; }
        public int PadeceLesion { get; set; }
        public string DescripcionLesion { get; set; }
        public string Secuelas { get; set; }    
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
