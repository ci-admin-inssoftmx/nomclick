using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntInfoNotificacion
    {
        public string remitente { get; set; }
        public string destinatario { get; set; }
        public string nombreDestinatario { get; set; }
        public string asunto { get; set; }
        public string mensaje { get; set; }
        public string plantilla { get; set; }
        public Dictionary<string, string> parametros { get; set; }
    }
}
