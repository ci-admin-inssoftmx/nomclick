using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntValidacionesCampo
    {
        public string campo { get; set; }
        public string regex { get; set; }
        public bool obligatorio { get; set; }
        public bool catalogo { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public string mensaje { get; set; }
    }
}
