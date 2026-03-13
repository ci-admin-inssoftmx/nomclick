using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAntecedentesFamiliares
    {
        public int IdAntecedentesFamiliares { get; set; }
        public EntCatAntecedentesFamiliares CatAntecedentesFamiliares { get; set; }
        public bool ExistenAntecedentesFamiliares { get; set; }
        public bool Abuelos { get; set; }
        public bool Padres { get; set; }
        public bool Hermanos { get; set; }
        public bool Hijos { get; set; }
        public string Otros { get; set; }
        public string Comentarios { get; set; }
        public int IdEmpleado { get; set; }

    }
}
