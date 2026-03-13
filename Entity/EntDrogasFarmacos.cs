using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntDrogasFarmacos
    {
        public int IdDrogasFarmacos { get; set; }
        public int ConsumaDrogasFarmacos { get; set; }
        public string TipoDrogasFarmacos { get; set; }
        public string TiempoDrogasFarmacos { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

    }
}
