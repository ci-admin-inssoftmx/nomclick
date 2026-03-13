using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Web;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfLogin : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        string message;
        public EntTipoMensaje TipoMensaje = new EntTipoMensaje();

        private void MostrarMensaje(string mensaje, string TipoMensaje)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {


                    string guid = Guid.NewGuid().ToString();
                    Session["AuthToken"] = guid;
                    Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                }
                solveProblemBase64Message();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void solveProblemBase64Message()
        {
        }

        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            // PnlMensaje.Visible = false;
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                // PnlMensaje.Visible = false;
                switch (lblTextoMensaje.Text)
                {
                    case "Favor de validar tu usuario y/o contraseña":
                        break;
                    case "Tu contraseña vencerá en 24 horas, favor de reestablecerla.":
                        GenerarAcceso();
                        break;
                    case "Hoy es la fecha límite para reestablecer tu contraseña.":
                        EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                        int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                        int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                        MostrarCambioContrasena(IdEmpresa, IdEmpleado);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(message, TipoMensaje.MensajeAlerta);
            }
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
        }
        protected void BtnAceptarCambioContrasena_Click(object sender, EventArgs e)
        {

        }

        protected void BtnAceptarAviso_Click(object sender, EventArgs e)
        {
            /*Se comenta debido a que se utiliza la nueva implementacion de LoginService*/
            /*try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                bool EstatusCambioContrasena = Convert.ToBoolean(AccesoUsuario.EstatusCambioContrasena);
                new BusLogin().ActualizarEstatusAvisoPrivacidad(IdEmpleado);
                if (EstatusCambioContrasena)
                {
                    VerificarVigenciaContrasena(IdEmpresa, IdEmpleado);
                }
                else
                {
                    MostrarCambioContrasena(IdEmpresa, IdEmpleado);
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(message, TipoMensaje.MensajeAlerta);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }*/
        }

        protected void BtnCancelarAviso_Click(object sender, EventArgs e)
        {
        }

        public void MostrarCambioContrasena(int IdEmpresa, int IdEmpleado)
        {
            try
            {
                new BusLogin().ObtenerMaxCaracteresStaff(IdEmpresa, null, null);
                string CaracteresEspeciales = new BusConfiguracionesEmpresas().ObtenerCaracteresEspecialesPorEmpresa(IdEmpresa);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(message, TipoMensaje.MensajeAlerta);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void MostrarAvisoPrivacidad(int IdEmpresa)
        {
            string AvisoPrivacidad = new BusLogin().ObtenerAvisoPrivacidad(IdEmpresa);
        }

        public void VerificarVigenciaContrasena(int IdEmpresa, int IdEmpleado)
        {
            try
            {
                string Mensaje = new BusSeguridadContrasenas().VerificarPeriodicidadContrasena(IdEmpresa, IdEmpleado);
                if (!string.IsNullOrEmpty(Mensaje))
                {
                    MostrarMensaje(Mensaje, TipoMensaje.MensajeAlerta);
                }
                else
                {
                    GenerarAcceso();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarAcceso()
        {
            /*Se comenta debido a que se utiliza la nueva implementacion de LoginService*/
            /*try {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                int TiempoSesionActiva = new BusConfiguracionesEmpresas().ObtenerTiempoSesionActivaPorEmpresa(IdEmpresa);
                Session.Timeout = TiempoSesionActiva;

                new BusAccesoUsuarios().ActualizarFechaUltimoAcceso(IdEmpleado);
                new BusLogin().ReiniciarIntentos(IdEmpleado);
                Response.Redirect("WfMenu.aspx", false);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }*/
        }
    }
}