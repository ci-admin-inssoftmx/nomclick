using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace com.inssoftmx.Entity
{
    public class EntSchedulerConfig
    {
        public int IdSchedulerEncuesta { get; set; }

        public EntEmpresas Empresa { get; set; }

        public string MailRemitente { get; set; }

        public string MailSubject { get; set; }

        public int DiasReminder1 { get; set; }

        public int DiasReminder2 { get; set; }

        public string LinkPlataformaSocio { get; set; }

        public string BodyHtmlEncuesta { get; set; }

        public int Estatus { get; set; }

        public EntCatTiposCorreos Correo { get; set; }

    }
}
