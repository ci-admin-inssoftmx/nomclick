using System;

namespace com.inssoftmx.Entity
{
    public class EntCentroDeNotificaciones
    {
        public string fecha { get; set; }
        public string nombreNotificacion { get; set; }
        public string empresa { get; set; }
        public string subEmpresa { get; set; }
        public string centroDeTrabajo { get; set; }
        public string estatus { get; set; }
        public string obligatorio { get; set; }
        public string tipoDeNotificacion { get; set; }
        public int idNotificacion { get; set; }
        public string idDoComp { get; set; }

        public string binario { get; set; }
    }
}
