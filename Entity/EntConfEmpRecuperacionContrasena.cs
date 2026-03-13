using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntConfEmpRecuperacionContrasena
    {
        /// <summary>
        /// url para redirigir que permita el cambio de contraseña
        /// </summary>
        public string urlRedirectEmp { get; set; }
        /// <summary>
        /// html por empresa para recuperacion de contraseña
        /// </summary>
        public string bodyHtmlEmp { get; set; }

        /// <summary>
        /// limite en minutos para validar el token o codigo de recuperacion de contraseña
        /// </summary>
        public int minutosValidacionToken { get; set; }
        /// <summary>
        /// remitente
        /// </summary>
        public string mailRemitente { get; set; }
    }
}
