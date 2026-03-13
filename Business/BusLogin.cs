using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace com.inssoftmx.Business
{
    public class BusLogin : BusAbstracta
    {
        public object Response { get; private set; }

        public EntAccesoUsuarios ValidarCredencialesAcceso(string tipoAcceso, string Usuario, string Password64)
        {
            string Password = new UtCifradoInformacion().desencriptar64(Password64);
            string CryptoPassword = new UtCifradoInformacion().Encriptar(Password);
            EntAccesoUsuarios AccesoUsuarios = new DatLogin().GetUsuarioPasswordActivo(tipoAcceso, Usuario, CryptoPassword);
            return AccesoUsuarios;
        }

        public Boolean VerificarUsuarioExistente(string tipoAcceso, string Usuario)
        {
            return new DatLogin().VerificarUsuarioExistente(tipoAcceso, Usuario);
        }

        public string ObtenerAvisoPrivacidad(int IdEmpresa)
        {
            string AvisoPrivacidad = new DatLogin().ObtenerAvisoPrivacidad(IdEmpresa);
            return AvisoPrivacidad;
        }

        public int ActualizarEstatusAvisoPrivacidad(string tipoAcceso, int IdEmpleado)
        {
            return new DatLogin().ActualizarEstatusAvisoPrivacidad(tipoAcceso, IdEmpleado);

        }

        public Boolean ActualizarContrasena(string tipoAcceso, int IdEmpleado, string Password64)
        {
            string Password = new UtCifradoInformacion().desencriptar64(Password64);
            string CryptoPassword = new UtCifradoInformacion().Encriptar(Password);
            int LineasAfectadas = new DatLogin().ActualizarContrasena(tipoAcceso, IdEmpleado, CryptoPassword);
            if (LineasAfectadas == 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public void ValidarEstatusEmpleado(string Usuario, string Password64)
        {
            string Password = new UtCifradoInformacion().desencriptar64(Password64);
            string CryptoPassword = new UtCifradoInformacion().Encriptar(Password);
            bool ExisteUsuarioContrasena = new DatLogin().VerificarUsuarioPassword(Usuario, CryptoPassword);
            if (ExisteUsuarioContrasena)
            {
                EntCatEstatus Estatus = new DatLogin().GetEstatusEmpleado(Usuario, CryptoPassword);
                switch (Estatus.IdEstatus)
                {
                    case 2:
                        throw new ApplicationException("Usuario inactivo, favor de contactar a tu administrador.");
                    case 3:
                        throw new ApplicationException("Usuario bloqueado, favor de contactar a tu administrador.");
                    case 4:
                        throw new ApplicationException("Has Excedido el número de intentos, favor de acceder en 24 hrs.");
                }

            }
        }

        public void ObtenerMaxCaracteresStaff(int IdEmpresa, TextBox txtNewPassword, TextBox txtNewPasswordConfirm)
        {
            int MaxCaracteresStaff = new BusConfiguracionesEmpresas().ObtenerMaximoCaracteresStaff(IdEmpresa);
            if (MaxCaracteresStaff == 0)
            {
                txtNewPassword.MaxLength = 16;
                txtNewPasswordConfirm.MaxLength = 16;
            }
            else
            {
                txtNewPassword.MaxLength = MaxCaracteresStaff;
                txtNewPasswordConfirm.MaxLength = MaxCaracteresStaff;
            }
        }

        public void ReiniciarIntentos(string tipoAcceso, int IdEmpleado)
        {
            int LineasAfectadas = new DatLogin().ReiniciarIntentos(tipoAcceso, IdEmpleado);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al reiniciar los intentos del usuario");
            }
        }

        public Boolean BuscaCorreoValido(string tipoAcceso, string correo, string usuarioAcceso)
        {
            return new DatLogin().BuscaCorreoValido(tipoAcceso, correo, usuarioAcceso);

        }

        public EntAccesoUsuarios getInfoEmpleado(string tipoAcceso, string correo, string usuarioAcceso)
        {

            EntAccesoUsuarios infoEmpleado = new DatLogin().getInfoUsuario(tipoAcceso, correo, usuarioAcceso);
            return infoEmpleado;

        }

        public EntRecuperacionContrasena getInfoRecuperacionContrasena(int idEmpleado)
        {

            EntRecuperacionContrasena infoRecuperacionContrasena = new DatLogin().getInfoRecuperacionContrasena(idEmpleado);
            return infoRecuperacionContrasena;

        }

        public EntConfEmpRecuperacionContrasena getinfoEmpresaRecuperacionContraseña(int idEmpresa)
        {
            return new DatLogin().getinfoEmpresaRecuperacionContraseña(idEmpresa);

        }

        public int insertInfoCodigoContrasena(EntRecuperacionContrasena entRecuperacionContrasena)
        {
            return new DatLogin().insertInfoCodigoContrasena(entRecuperacionContrasena);
        }

        public int updateInfoCodigoContrasena(EntRecuperacionContrasena entRecuperacionContrasena)
        {
            return new DatLogin().updateInfoCodigoContrasena(entRecuperacionContrasena);
        }

        public EntRecuperacionContrasena getInfoRecuperacionContrasenaByCode(string codigo)
        {

            EntRecuperacionContrasena infoRecuperacionContrasena = new DatLogin().getInfoRecuperacionContrasenaByCode(codigo);
            return infoRecuperacionContrasena;

        }

        public void generaPDF()
        {


        }
        public string encrypt()
        {
            Random obj = new Random();
            string posibles = ConfigurationManager.AppSettings.Get("CodigoCaracteres");
            int longitud = posibles.Length;
            char letra;
            int longitudnuevacadena = int.Parse(ConfigurationManager.AppSettings.Get("NumeroCaracteres"));
            string nuevacadena = "";
            for (int i = 0; i < longitudnuevacadena; i++)
            {
                letra = posibles[obj.Next(longitud)];
                nuevacadena += letra.ToString();
            }
            return nuevacadena;
        }

        public List<EntCorreoInformativo> llenadatosCorreoInformativo(string idEmpresa, int tipoEnvio)
        {       
            List<EntCorreoInformativo> listCorreoinformativo = new List<EntCorreoInformativo>();
            DataTable dt = new DataTable();
            dt = obtenerInfoCorreo(idEmpresa, tipoEnvio);

            foreach (DataRow dr in dt.Rows)
            {
                EntCorreoInformativo entCorreoInformativo = new EntCorreoInformativo();
                entCorreoInformativo.email = dr["email"].ToString(); ;
                entCorreoInformativo.nombre = dr["nombre"].ToString(); ;
                entCorreoInformativo.MailRemitente = dr["MailRemitente"].ToString(); ;
                entCorreoInformativo.MailSubject = dr["MailSubject"].ToString(); ;
                entCorreoInformativo.DiasReminder1 = dr["DiasReminder1"].ToString(); ;
                entCorreoInformativo.DiasReminder2 = dr["DiasReminder2"].ToString(); ;
                entCorreoInformativo.LinkPlataformaSocio = dr["LinkPlataformaSocio"].ToString(); ;
                entCorreoInformativo.BodyHtmlEncuesta = dr["BodyHtmlEncuesta"].ToString(); ;
                entCorreoInformativo.Estatus = dr["Estatus"].ToString(); ;
              
                listCorreoinformativo.Add(entCorreoInformativo);
            }
          
            return listCorreoinformativo;
        }

        private DataTable obtenerInfoCorreo(string idEmpresa, int tipoEnvio)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerCorreosUsuarios", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpresa", idEmpresa);
                    com.Parameters.AddWithValue("@tipoCorreo", tipoEnvio);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Valida si el rol del usuario es Master.
        /// </summary>
        /// <returns>True si es Master, en caso contrario false.</returns>
        public bool esMaster(int idEmpleado)
        {
            return new DatLogin().esMaster(idEmpleado);
        }
    }
}
