using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using AgenteEncuestaEntities.DTOs;
using AgenteEncuestaFramework.Mail;

namespace com.inssoftmx.Utils
{
    public class UtNotificaciones
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Constante NOMBRE_DESTINATARIO.
        /// </summary>
        private static readonly string SATISFACTORIO = "Satisfactorio";

        /// <summary>
        /// Constante NOMBRE_DESTINATARIO.
        /// </summary>
        private static readonly string NOMBRE_DESTINATARIO = "{nombreDestinatario}";

        /// <summary>
        /// Constante MENSAJE.
        /// </summary>
        private static readonly string MENSAJE = "{mensaje}";

        /// <summary>
        /// Metodo que realiza el envio de correo electronico.
        /// </summary>
        /// <param name="info">Objecto con la informacion de la notificaciona enviar.</param>
        /// <returns>True si el envio es satisfactorio, en caso contrario false.</returns>
        public static bool enviarCorreo(EntInfoNotificacion info)
        {
            bool respuesta = false;

            EmailDto EmailDto = new EmailDto();
            RespuestaDto resultado = new RespuestaDto();
            SendinBlueClient objSent = new SendinBlueClient();

            try
            {
                if (info != null)
                {
                    EmailDto.From = info.remitente;
                    EmailDto.To = info.destinatario;
                    EmailDto.Subject = info.asunto;
                    EmailDto.Body = generarCuerpo(info);

                    resultado = objSent.EnviarMail(EmailDto);

                    log.Debug("Resultado del envio: " + resultado.Codigo);
                    log.Debug("Resultado del envio: " + resultado.Mensaje);

                    respuesta = SATISFACTORIO.Equals(resultado.Codigo);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }


            return respuesta;
        }

        /// <summary>
        /// Metodo que genera el cuerpo del correo con base la informacion de la notificacion.
        /// </summary>
        /// <param name="info">Objeto con la informacion de la notificacion.</param>
        /// <returns>Cuerpo del correo.</returns>
        private static string generarCuerpo(EntInfoNotificacion info)
        {
            string cuerpo = (!string.IsNullOrEmpty(info.plantilla) ? info.plantilla : info.mensaje);

            if (!string.IsNullOrEmpty(cuerpo))
            {
                cuerpo = cuerpo.Replace(NOMBRE_DESTINATARIO, info.nombreDestinatario).
                    Replace(MENSAJE, info.mensaje);

                if (info.parametros != null && info.parametros.Count > 0)
                {
                    foreach (KeyValuePair<string, string> parametro in info.parametros)
                    {
                        cuerpo = cuerpo.Replace("{" + parametro.Key + "}", parametro.Value);
                    }
                }
            }

            return cuerpo;
        }
    }
}
