using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPoliticas
    {
        public int idDoComp { get; set; }
        public int idEmpresa { get; set; }
        public byte[] docBinario { get; set; }
        public string docBinarioStr { get; set; }
        public int idCentroDeTrabajo { get; set; }
        public string nombreDoc { get; set; }
        public string fechaVigor { get; set; }
        public string fechaVigencia { get; set; }
        public int obligatorio { get; set; }
        public EntTipoComunicado entTipoComunicado { get; set; }
        public string estatus { get; set; }
        public string estatusProceso { get; set; }
        public EntEstatusProceso entEstatusProceso { get; set; }
        public string estadisticaLectura { get; set; }

    }
}
