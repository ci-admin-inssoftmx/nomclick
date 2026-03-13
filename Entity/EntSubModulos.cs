using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntSubModulos
    {
        public int IdSubModulo { get; set; }
        public string DescSubModulo { get; set; }
        public EntModulos Modulo { get; set; }
        public string URL { get; set; }
        public int Estatus { get; set; }
    }
}
