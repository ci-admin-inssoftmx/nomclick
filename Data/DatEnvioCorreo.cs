using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using AgenteEncuestaFramework.Mail;
using AgenteEncuestaEntities.DTOs;
using com.inssoftmx.Entity;
using System.Collections.Generic;

namespace com.inssoftmx.Data
{
    public class DatEnvioCorreo 
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        string[] mensaje = new String[2];
        public  DataTable ObtenerInfoCorreo(int IdTipoCorreo, int IdEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT MailRemitente, MailSubject,LinkPlataformaSocio,BodyHtmlEncuesta FROM dbo.tb_SchedulerConfig WHERE  IdCatTipoCorreo = " + IdTipoCorreo + " AND IdEmpresa= " + IdEmpresa + " ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public void EnviaCorreoAltaUsuario(string TipoUsuario, string IdEmpresa, string IdUsuario, string ClaveUsuario, string Password, string NombreUsuario, string tipoAcceso)
        {
            try
            {
                //TipoUsuario (hace refrencia a 1 = Staff , 2= colaborador)
                //tipoAcceso (hace referencia a 1= Portal externo, 2= portal ADH)

                string tipoCorreo = (tipoAcceso == "2") ? TipoUsuario : "3";

                EmailDto EmailDto = new EmailDto();
                RespuestaDto resultado = new RespuestaDto();
                SendinBlueClient objSent = new SendinBlueClient();
                DataTable dt = new DataTable();


                dt = getInfoCorreoSend(tipoCorreo);
                string[] results = new string[2];

                if (TipoUsuario == "1")
                {
                    #region Empleados
                    results = searchDataUserEmployee(IdEmpresa, IdUsuario);
                    if (results[0] != "3")
                    {
                        EmailDto.To = results[0];
                        EmailDto.Subject = "All Do Healthy";
                        EmailDto.From = dt.Rows[0]["MailRemitente"].ToString();
                        EmailDto.Body = dt.Rows[0]["BodyHtmlEncuesta"].ToString();
                        EmailDto.LinkSitio = dt.Rows[0]["LinkPlataformaSocio"].ToString();
                        EmailDto.IdSocio = IdUsuario;
                        EmailDto.Nombre = results[1];
                        EmailDto.Usuario = ClaveUsuario;
                        EmailDto.Password = Password;
                        //Metodo para enviar al correo electronico  el nombre de usuario y la contraseña
                        resultado = objSent.EnviarMail(EmailDto);
                    }
                    #endregion
                }
                else
                {
                    #region Colaboradores
                    results = searchDataUserPartner(IdEmpresa, IdUsuario);
                    if (results[0] != "3")
                    {
                        //Si trae correo llenamos el DTO
                        EmailDto.To = results[0];
                        EmailDto.Subject = "All Do Healthy";
                        EmailDto.From = dt.Rows[0]["MailRemitente"].ToString();
                        EmailDto.Body = dt.Rows[0]["BodyHtmlEncuesta"].ToString();
                        EmailDto.LinkSitio = dt.Rows[0]["LinkPlataformaSocio"].ToString();
                        EmailDto.IdSocio = IdUsuario;
                        EmailDto.Nombre = results[1];
                        EmailDto.Usuario = ClaveUsuario;
                        EmailDto.Password = Password;
                        //Metodo para enviar al correo electronico  el nombre de usuario y la contraseña
                        resultado = objSent.EnviarMail(EmailDto);
                        int GetResult = InsertShedulerNoti(IdUsuario);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertShedulerNoti(string IdEmpleado)
        {
            try
            {
                DatUtEnvioCorreos ObjEmail = new DatUtEnvioCorreos();
                int ReturnI = ObjEmail.InsertSheduler(IdEmpleado);
                return ReturnI;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        //Obtiene Informacion para el envio de correo
        public DataTable getInfoCorreoSend(string tipoUsuario)
        {
            try
            {
                DatUtEnvioCorreos ObjEmail = new DatUtEnvioCorreos();
                DataTable dt = new DataTable();
                dt = ObjEmail.getInfoCorreo(tipoUsuario);

                return dt;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public String[] searchDataUserPartner(string IdEmpresa, string IdUsuario)
        {
            try
            {
                DatUtEnvioCorreos UtilsEmai = new DatUtEnvioCorreos();
                string[] ret = new string[2];
                //Consulta- trae Email y Nombres
                Object[] sqlParameters = new Object[2];
                DataTable dt = new DataTable();
                sqlParameters[0] = IdEmpresa;
                sqlParameters[1] = IdUsuario;
                dt = UtilsEmai.SearchDataUserPartner(IdEmpresa, IdUsuario);
                DataRow newRow = dt.NewRow();
                //Email
                ret[0] = dt.Rows[0][0].ToString();
                //Nombres
                ret[1] = dt.Rows[0][1].ToString() + " " + dt.Rows[0][2].ToString() + " " + dt.Rows[0][3].ToString();

                if (ret[0] == null || ret[0] == "")
                {
                    mensaje[0] = "3";
                    mensaje[1] = "Usuario no tiene registrado un correo electronico";
                    return mensaje;
                }

                return ret;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public String[] searchDataUserEmployee(string IdEmpresa, string IdUsuario)
        {
            try
            {
                DatUtEnvioCorreos UtilsEmail = new DatUtEnvioCorreos();
                string[] ret = new string[2];
                //Consulta- trae Email y Nombres
                Object[] sqlParameters = new Object[2];
                DataTable dt = new DataTable();
                sqlParameters[0] = IdEmpresa;
                sqlParameters[1] = IdUsuario;
                dt = UtilsEmail.SearchDataUserEmployee(IdEmpresa, IdUsuario);
                DataRow newRow = dt.NewRow();
                //Asigna Email
                ret[0] = dt.Rows[0][0].ToString();
                //Asigna Nombre
                ret[1] = dt.Rows[0][1].ToString() + " " + dt.Rows[0][2].ToString() + " " + dt.Rows[0][3].ToString();

                if (ret[0] == null || ret[0] == "")
                {
                    mensaje[0] = "3";
                    mensaje[1] = "Usuario no tiene registrado un correo electronico";
                    return mensaje;
                }

                return ret;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public void EnviaCorreo(EntAccesoUsuarios entAccesoUsuarios, string TipoUsuario)
        {
            try
            {
                //TipoUsuario (hace refrencia a 1 = Staff , 2= colaborador)
                //tipoAcceso (hace referencia a 1= Portal externo, 2= portal ADH)

                int tipoCorreo = (entAccesoUsuarios.TipoAcceso == 2) ? entAccesoUsuarios.TipoAcceso : 3;
                int empresa = entAccesoUsuarios.Empleado.Empresa.IdEmpresa;
                DataTable results = new DatEnvioCorreo().ObtenerInfoCorreo(int.Parse(TipoUsuario), empresa);

                if (results.Rows.Count > 0)
                {
                    EmailDto EmailDto = new EmailDto();
                    RespuestaDto resultado = new RespuestaDto();
                    SendinBlueClient objSent = new SendinBlueClient();

                    EmailDto.To = entAccesoUsuarios.Empleado.Email;
                    EmailDto.Subject = results.Rows[0]["MailSubject"].ToString();
                    EmailDto.From = results.Rows[0]["MailRemitente"].ToString();
                    string cuerpoCorreo = results.Rows[0]["BodyHtmlEncuesta"].ToString();
                    cuerpoCorreo = cuerpoCorreo.Replace("{tipoBienvenida}", Convert.ToInt16(TipoUsuario) == 2 ? "WfLoginSocios.aspx" : "WfLogin.aspx");
                    EmailDto.Body = cuerpoCorreo;

                    EmailDto.LinkSitio = results.Rows[0]["LinkPlataformaSocio"].ToString();
                    EmailDto.IdSocio = entAccesoUsuarios.Empleado.IdEmpleado.ToString();
                    EmailDto.Nombre = entAccesoUsuarios.Empleado.Nombres;
                    EmailDto.Usuario = entAccesoUsuarios.Usuario;
                    EmailDto.Password = entAccesoUsuarios.Contrasenia;
                    //Metodo para enviar al correo electronico  el nombre de usuario y la contraseña
                    resultado = objSent.EnviarMail(EmailDto);
                }

            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public void EnvioCorreosProximaConsulta(EntSchedulerConfig Configuraciones, EntEmpleado Empleado, EntEvolucionMedica ConsultaMedica)
        {
            try
            {
                EmailDto EmailDto = new EmailDto();
                RespuestaDto resultado = new RespuestaDto();
                SendinBlueClient ObjSend = new SendinBlueClient();

                string Body = "";
                if (ConsultaMedica.FechaProximaConsultaMedica == "2015-01-01 07:00:00.00")
                {
                    Body = Configuraciones.BodyHtmlEncuesta.Replace("$NombreDelPaciente$", Empleado.NombreCompleto).Replace("$FechaProximaConsulta$", "Sin próxima consulta");
                }
                else
                {
                    Body = Configuraciones.BodyHtmlEncuesta.Replace("$NombreDelPaciente$", Empleado.NombreCompleto).Replace("$FechaProximaConsulta$", ConsultaMedica.FechaProximaConsultaMedica.Substring(0, 16));
                }
                EmailDto.To = Empleado.Email;
                EmailDto.Subject = Configuraciones.MailSubject;
                EmailDto.From = Configuraciones.MailRemitente;
                EmailDto.Body = Body;
                EmailDto.LinkSitio = Configuraciones.LinkPlataformaSocio;
                EmailDto.IdSocio = Empleado.IdEmpleado.ToString();
                EmailDto.Nombre = Empleado.NombreCompleto;
                EmailDto.Usuario = "";
                EmailDto.Password = "";


                resultado = ObjSend.EnviarMail(EmailDto);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public void enviaCorreoRecuperacionContrasena(EntRecuperacionContrasena entRecuperacionContrasena)
        {
            try
            {
                EmailDto EmailDto = new EmailDto();
                RespuestaDto resultado = new RespuestaDto();
                SendinBlueClient objSent = new SendinBlueClient();

                EmailDto.To = entRecuperacionContrasena.enviarA;
                EmailDto.Subject = entRecuperacionContrasena.asunto;
                EmailDto.From = entRecuperacionContrasena.enviarDesde;
                EmailDto.Body = entRecuperacionContrasena.bodyHtml;
                resultado = objSent.EnviarMail(EmailDto);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public void enviaCorreoInformativo(List<EntCorreoInformativo> entCorreoInformativo)
        {
            EmailDto EmailDto = new EmailDto();
            RespuestaDto resultado = new RespuestaDto();
            SendinBlueClient objSent = new SendinBlueClient();

            foreach (var item in entCorreoInformativo)
            {
                EmailDto.Nombre = item.nombre;
                EmailDto.Body = item.BodyHtmlEncuesta;
                EmailDto.To = item.email;
                EmailDto.Subject = item.MailSubject;
                EmailDto.From = item.MailRemitente;
                resultado = objSent.EnviarMail(EmailDto);
            }

        }

    }
}