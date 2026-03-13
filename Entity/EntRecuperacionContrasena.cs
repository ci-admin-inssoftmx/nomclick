using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRecuperacionContrasena
    {
        /// <summary>
        /// id del codigo generado aleatoriamente
        /// </summary>
        public int idCodigo { get; set; }
        /// <summary>
        /// codigo generado para la recuperacion de contraseña
        /// </summary>
        public string codigoContrasena { get; set; }
        /// <summary>
        /// id del empleado al cual se hara la recuperacion de contraseña
        /// </summary>
        public int idEmpleado { get; set; }
        /// <summary>
        /// fecha limite para validar el codigo generado
        /// </summary>
        public DateTime fechaLimite { get; set; }
        /// <summary>
        /// status del codigo
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// id de la empresa
        /// </summary>
        public int idEmpresa { get; set; }
        /// <summary>
        /// fecha cambio de estatus
        /// </summary>
        public DateTime fechaStatus { get; set; }
        /// <summary>
        /// url para redirigir la recuperacion de contraseña
        /// </summary>
        public string urlRedirect { get; set; }
        /// <summary>
        /// cuerpo del correo para la recuperacion de contraseña
        /// </summary>
        public string bodyHtml { get; set; }
        /// <summary>
        /// correo destinatario
        /// </summary>
        public string enviarA { get; set; }
        /// <summary>
        /// correo remitente
        /// </summary>
        public string enviarDesde { get; set; }
        /// <summary>
        /// correo asunto
        /// </summary>
        public string asunto { get; set; }
    }
}
