
using System.Collections.Generic;

namespace com.inssoftmx.Entity
{
    public class EntGuiaReferencia
    {
        public int idGuia { get; set; }
        public string desc { get; set; }
        public string descripcionAbrev { get; set; }
        public string version { get; set; }
        public string estatus { get; set; }
        public List<EntSeccion> secciones { get; set; }
    }
}