using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntNivel
    {
        public int idNivel { get; set; }
        public string descripcion { get; set; }
        public int idPadre { get; set; }
        public List<EntNivel> subNiveles { get; set; }
    }
}
