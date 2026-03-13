using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using com.inssoftmx.Business;
using com.inssoftmx.Utils;
using System.Data;

namespace ADHAdmin
{
    public partial class WfUsuarios : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    ObtenerTituloModulo();
                    //LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                    //LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                    MostrarPaneles(false, false, false);

                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            modulo.Value = Acciones.Alta.ToString();
                            TituloModulo("ALTA");
                            break;
                        case Acciones.Baja:
                            modulo.Value = Acciones.Baja.ToString();
                            TituloModulo("BAJA");
                            break;
                        case Acciones.Consulta:
                            modulo.Value = Acciones.Consulta.ToString();
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Modificaciones:
                            modulo.Value = Acciones.Modificaciones.ToString();
                            TituloModulo("MODIFICACIÓN");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        //Lleno informacion de estatus y roles por empresa
        public void LlenaInformacionDdl(int IdEmpresaBusqueda)
        {
            try {
                //int IdEmpresaBusqueda = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));
                //if (DdlEmpresa.SelectedValue != IdEmpresaBusqueda.ToString())
                //{
                //    DdlSubEmpresa.SelectedValue = IdEmpresaBusqueda.ToString();
                //}

                //Lleno rol
                List<EntRoles> listEntRoles = new BusRoles().ObtenerRolesActivosPorEmpresa(IdEmpresaBusqueda);
                //ddlRol.DataTextField = "DescRol";
                //ddlRol.DataValueField = "IdRol";
                //ddlRol.DataSource = listEntRoles;
                //ddlRol.DataBind();
                //Lleno Estatus
                List<EntCatEstatus> listCatEstatus = new BusAccesoUsuarios().ObtenerListaEstatusPorEmpresa(IdEmpresaBusqueda);
                //ddlEstatus.DataTextField = "DescripcionEstatus";
                //ddlEstatus.DataValueField = "IdEstatus";
                //ddlEstatus.DataSource = listCatEstatus;
                //ddlEstatus.DataBind();
                //ddlEstatus.SelectedValue = "1";
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void MostrarPaneles(bool Alta, bool Consulta, bool Botones)
        {
            //PnlAlta.Visible = Alta;
            //PnlConsulta.Visible = Consulta;
            //PnlBotones.Visible = Botones;
            //lblRestablecer.Visible = (Accion == "1") ? false : true;
            //ddlRestablecerContrasenia.Visible = (Accion == "1") ? false : true;
        }

        //Boton cancelar
        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                ObtenerTituloModulo();
                //LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                //LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                MostrarPaneles(false, false, false);
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {

                    case Acciones.Alta:
                        LlenaInformacionDdl(IdEmpresa);
                        break;
                    case Acciones.Baja:
                        break;
                    case Acciones.Consulta:
                        break;
                    case Acciones.Modificaciones:
                        LlenaInformacionDdl(IdEmpresa);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntAccesoUsuarios ObtenerEntidadUsuarioAlta()
        {
            try {
                //int IdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));
                //string TipoUsuario = ddlTipoUsuario.SelectedValue;
                EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
                entAccesoUsuarios.IdAccesoUsuarioColaborador = Convert.ToInt32(hfIdUsuario.Value); //Incrementable 
                                                                                                   //entAccesoUsuarios.TipoAcceso = int.Parse(ddlTipoAcceso.SelectedValue);
                                                                                                   //entAccesoUsuarios.Usuario = txtUsuario.Text;
                                                                                                   //entAccesoUsuarios.Contrasenia = txtContrasenia.Text;
                                                                                                   //entAccesoUsuarios.PasswordEncriptado = new UtCifradoInformacion().Encriptar(txtContrasenia.Text);
                entAccesoUsuarios.AvisoPrivacidad = 0;
                entAccesoUsuarios.FechaAvisoPrivacidad = null;
                entAccesoUsuarios.FechaUltimoAcceso = null;
                entAccesoUsuarios.EstatusCambioContrasena = 0;
                entAccesoUsuarios.FechaCreacion = DateTime.Now;
                entAccesoUsuarios.Intentos = 0;
                entAccesoUsuarios.Estatus = new EntCatEstatus();
                //entAccesoUsuarios.Estatus.IdEstatus = int.Parse(ddlEstatus.SelectedValue);
                string IdEmpleado = Session["keyIdEmpleado"].ToString();
                entAccesoUsuarios.Empleado = new EntEmpleado();

                entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(IdEmpleado);
                //entAccesoUsuarios.Empleado.Nombres = txtEmpleado.Text;
                //entAccesoUsuarios.Empleado.Email = lblEmail.Text;
                entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
                entAccesoUsuarios.Empleado.Empresa.IdEmpresa = IdEmpresa;

                //if (TipoUsuario == "1")
                //{
                //    if (ddlRol.SelectedValue != string.Empty)
                //    {
                //        entAccesoUsuarios.Rol = new EntRoles();
                //        entAccesoUsuarios.Rol.IdRol = int.Parse(ddlRol.SelectedValue);
                //    }
                //    else
                //    {
                //        throw new ApplicationException("Es necesario seleccionar un rol");
                //    }

                //}

                return entAccesoUsuarios;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntAccesoUsuarios ObtenerEntidadUsuarioModificacion()
        {
            try {
                //string TipoUsuario = ddlTipoUsuario.SelectedValue;
                EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
                entAccesoUsuarios.IdAccesoUsuarioColaborador = Convert.ToInt32(hfIdUsuario.Value); //Incrementable 
                                                                                                   //entAccesoUsuarios.TipoAcceso = int.Parse(ddlTipoAcceso.SelectedValue);
                                                                                                   //entAccesoUsuarios.Usuario = txtUsuario.Text;
                                                                                                   //if (ddlRestablecerContrasenia.SelectedValue == "1")//SI
                                                                                                   //{
                                                                                                   //    entAccesoUsuarios.Contrasenia = txtContrasenia.Text;
                                                                                                   //    entAccesoUsuarios.PasswordEncriptado = new UtCifradoInformacion().Encriptar(txtContrasenia.Text);
                                                                                                   //}
                entAccesoUsuarios.AvisoPrivacidad = 0;
                entAccesoUsuarios.FechaAvisoPrivacidad = null;
                entAccesoUsuarios.FechaUltimoAcceso = null;
                entAccesoUsuarios.EstatusCambioContrasena = 0;
                entAccesoUsuarios.FechaCreacion = DateTime.Now;
                entAccesoUsuarios.Intentos = 0;
                entAccesoUsuarios.Estatus = new EntCatEstatus();
                //entAccesoUsuarios.Estatus.IdEstatus = int.Parse(ddlEstatus.SelectedValue);
                string IdEmpleado = Session["keyIdEmpleado"].ToString();
                entAccesoUsuarios.Empleado = new EntEmpleado();

                entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(IdEmpleado);
                //entAccesoUsuarios.Empleado.Nombres = txtEmpleado.Text;
                //entAccesoUsuarios.Empleado.Email = lblEmail.Text;
                entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
                entAccesoUsuarios.Empleado.Empresa.IdEmpresa = IdEmpresa;
                //if (TipoUsuario == "1")
                //{
                //    entAccesoUsuarios.Rol = new EntRoles();
                //    entAccesoUsuarios.Rol.IdRol = int.Parse(ddlRol.SelectedValue);
                //}
                return entAccesoUsuarios;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        //Boton Aceptar
        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                //int IdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));
                //bool restablecerContrasenia = (ddlRestablecerContrasenia.SelectedValue == "1") ? true : false;

                //string TipoUsuario = ddlTipoUsuario.SelectedValue;
                //if (TipoUsuario != "0")
                //{
                //    #region
                //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                //    {
                //        case Acciones.Alta:
                //            EntAccesoUsuarios AccesoUsuario = ObtenerEntidadUsuarioAlta();
                //            if (TipoUsuario == "1")//Staff
                //            {
                //                new BusAccesoUsuarios().InsertaUsuarioStaff(AccesoUsuario, TipoUsuario);
                //            }
                //            else //Colaborador
                //            {
                //                new BusAccesoUsuarios().InsertaUsuarioColaborador(AccesoUsuario, TipoUsuario);
                //            }

                //            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                //            MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //         Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                //            limpiaControlesAlta();

                //            MostrarPaneles(false, false, false);
                //            break;

                //        case Acciones.Modificaciones:
                //            AccesoUsuario = ObtenerEntidadUsuarioModificacion();
                //            Session["Usuario"] = AccesoUsuario;
                //            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                //            MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //            Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);

                //            MostrarPaneles(false, false, false);
                //            break;
                //    }
                //    #endregion
                //}
                //else
                //{
                //    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //        "Seleccione el tipo de usuario", TipoMensaje.MensajeAlerta, ImgNotificacion);
                //}
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void ddlRestablecerContrasenia_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Asigna nueva contraseña
            try
            {
                
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
              
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        public void limpiaControlesAlta()
        {
            try {
                //LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                //LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                LlenaInformacionDdl(IdEmpresa);
                //txtId.Text = string.Empty;
                //txtEmpleado.Text = string.Empty;
                //txtContrasenia.Text = string.Empty;
                //txtUsuario.Text = string.Empty;
                //txtIdBusqueda.Text = string.Empty;
                //txtNombreBusqueda.Text = string.Empty;
                //ddlTipoUsuario.SelectedValue = "0";
                //ddlTipoAcceso.SelectedValue = "2";
                //gvEmpleado.Visible = false;
                //DdlSubEmpresa.Enabled = true;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenienEmpleadosUsuario()
        {
            try {
                //.Enabled = false;
                //int IdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));


                //int Tipoempleado = ddlTipoUsuario.SelectedIndex;
                //string NoColaborador = txtIdBusqueda.Text;
                //string Nombre = txtNombreBusqueda.Text;
                //ImagenesAccionesGrid(gvEmpleado, Accion);
                DataTable dt = new DataTable();

                if (Accion == "1")
                {
                    //Consulta usuario sin usuario
                    //dt = new BusAccesoUsuarios().ObtenerUsuariosEmpleadosSinUsuario(Tipoempleado, NoColaborador, Nombre, IdEmpresa);
                }
                else
                {
                    //Obtiene usuarios activos para baja,conuslta y modificacion
                    //dt = new BusAccesoUsuarios().ObtenerUsuariosEmpleados(Tipoempleado, NoColaborador, Nombre, IdEmpresa, Accion);
                }

                if (dt.Rows.Count == 0)
                {
                    //Manda mensaje
                    //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                    //    "No existe información.", TipoMensaje.MensajeAlerta, ImgNotificacion);

                    //gvEmpleado.Visible = false;
                }
                else {

                    //gvEmpleado.DataSource = dt;
                    //gvEmpleado.DataBind();
                    //gvEmpleado.Visible = true;
                }

                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        break;
                    case Acciones.Baja:
                        break;
                    case Acciones.Consulta:
                        //PnlConsulta.Visible = false;
                        break;
                    case Acciones.Modificaciones:
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        //Selecciona del grid un registro

        protected void gvEmpleado_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try
            {
                //int idKey = int.Parse(gvEmpleado.DataKeys[e.NewSelectedIndex].Value.ToString());
                //Session["keyIdEmpleado"] = idKey;                
                //Label lblNoColaborador = (Label)gvEmpleado.Rows[e.NewSelectedIndex].FindControl("lblIdEmpleadoGrid");
                //HiddenField hfIdEmpresa = (HiddenField)gvEmpleado.Rows[e.NewSelectedIndex].FindControl("hfIdEmpresa");
                //Label lblNombreEmpleado = (Label)gvEmpleado.Rows[e.NewSelectedIndex].FindControl("lblNombreGrid");
                //Label lblCorreoEmpleado = (Label)gvEmpleado.Rows[e.NewSelectedIndex].FindControl("lblEmailGrid");
                //lblEmail.Text = lblCorreoEmpleado.Text;
                //int IdEmpresaUsuario = Convert.ToInt32(hfIdEmpresa.Value);
                //LlenaInformacionDdl(IdEmpresaUsuario);
                //DdlSubEmpresa.Enabled = false;

                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        #region Alta
                        //EntSeguridad Seguridad = new UtSeguridadAcceso().PreValidacionesPassword(IdEmpresaUsuario, txtContrasenia, ddlTipoUsuario.SelectedValue);
                        //ValidacionesFiltro(Seguridad);
                        MostrarPaneles(true, false, true);
                        //txtId.Text = lblNoColaborador.Text;
                        //txtEmpleado.Text = lblNombreEmpleado.Text;
                        //lblEmail.Text = lblCorreoEmpleado.Text;
                        // PnlAlta.Enabled = true;
                        //RolUsuarios.Visible = (ddlTipoUsuario.SelectedValue == "1") ? true : false;
                        #endregion
                        break;
                    case Acciones.Baja:
                        #region Baja
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionEliminar);
                        //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        //    Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        #endregion
                        break;
                    case Acciones.Consulta:
                        #region Consulta
                        //if (ddlTipoUsuario.SelectedValue != "0")
                        //{

                        //    if (ddlTipoUsuario.SelectedValue == "1")
                        //    {
                        //        //staff
                        //        EntAccesoUsuarios entAccesoUsuarios = new BusAccesoUsuarios().ObtenerUsuarioStaff(idKey);


                        //        lblEmpresaDesc.Text = entAccesoUsuarios.Empleado.Empresa.DescEmpresa;
                        //        lblTipoUsuarioDesc.Text = entAccesoUsuarios.TipoUsuarioDesc;
                        //        lblTipoAccesoDesc.Text = entAccesoUsuarios.TipoAccesoDesc;
                        //        lblIdEmpleadoDesc.Text = entAccesoUsuarios.Empleado.NoColaborador;
                        //        lblNombreEmpleadoDesc.Text = entAccesoUsuarios.Empleado.Nombres;
                        //        lblUsuarioDesc.Text = entAccesoUsuarios.Usuario;
                        //        lblContraseniaDesc.Text = entAccesoUsuarios.Contrasenia;
                        //        lblFechaCreacionDesc.Text = entAccesoUsuarios.FechaCreacion.ToString("dd/MM/yyyy");

                        //        string FechaUltimoAcceso = entAccesoUsuarios.FechaUltimoAcceso.ToString();
                        //        string[] FechaUltimoAccesoSplit = FechaUltimoAcceso.Split(' ');
                        //        lblUltimoAccesoDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? FechaUltimoAccesoSplit[0] : "";

                        //        string fechaAviso = entAccesoUsuarios.FechaAvisoPrivacidad.ToString();
                        //        string[] fechaAvisoSplit = fechaAviso.Split(' ');
                        //        lblFechaAvisoDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? fechaAvisoSplit[0] : ""; ;

                        //        lblAvisoPrivacidadDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? "SI" : "NO";

                        //        lblRolDesc.Text = entAccesoUsuarios.Rol.DescRol;
                        //        lblEstatusDesc.Text = entAccesoUsuarios.Estatus.DescripcionEstatus;
                        //    }
                        //    else {
                        //        //Colaborador
                        //        EntAccesoUsuarios entAccesoUsuarios = new BusAccesoUsuarios().ObtenerUsuarioColaborador(idKey);
                        //        lblEmpresaDesc.Text = entAccesoUsuarios.Empleado.Empresa.DescEmpresa;
                        //        lblTipoUsuarioDesc.Text = entAccesoUsuarios.TipoUsuarioDesc;
                        //        lblTipoAccesoDesc.Text = entAccesoUsuarios.TipoAccesoDesc;
                        //        lblIdEmpleadoDesc.Text = entAccesoUsuarios.Empleado.NoColaborador;
                        //        lblNombreEmpleadoDesc.Text = entAccesoUsuarios.Empleado.Nombres;
                        //        lblUsuarioDesc.Text = entAccesoUsuarios.Usuario;
                        //        lblContraseniaDesc.Text = entAccesoUsuarios.Contrasenia;
                        //        lblFechaCreacionDesc.Text = entAccesoUsuarios.FechaCreacion.ToString("dd/MM/yyyy");
                        //        string FechaUltimoAcceso = entAccesoUsuarios.FechaUltimoAcceso.ToString();
                        //        string[] FechaUltimoAccesoSplit = FechaUltimoAcceso.Split(' ');
                        //        lblUltimoAccesoDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? FechaUltimoAccesoSplit[0] : "";

                        //        string fechaAviso = entAccesoUsuarios.FechaAvisoPrivacidad.ToString();
                        //        string[] fechaAvisoSplit = fechaAviso.Split(' ');
                        //        lblFechaAvisoDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? fechaAvisoSplit[0] : "";

                        //        lblAvisoPrivacidadDesc.Text = (entAccesoUsuarios.AvisoPrivacidad.ToString() == "1") ? "SI" : "NO";

                        //        //lblRolDesc.Text = entAccesoUsuarios.Rol.DescRol;
                        //        lblEstatusDesc.Text = entAccesoUsuarios.Estatus.DescripcionEstatus;

                        //        lblRolDesc.Visible = false;
                        //        lblRolC.Visible = false;
                        //    }
                        //    PnlConsulta.Visible = true;
                        //    DivContraseña.Visible = false;
                        //}
                        #endregion
                        break;
                    case Acciones.Modificaciones:
                        #region Modificación
                        //switch (ddlTipoUsuario.SelectedValue)
                        //{
                        //    case "1":
                        //        //staff
                        //        EntAccesoUsuarios entAccesoUsuarios = new BusAccesoUsuarios().ObtenerUsuarioStaff(idKey);
                        //        // ddlEmpresa.SelectedValue = entAccesoUsuarios.Empleado.Empresa.IdEmpresa.ToString();
                        //        //ddlTipoUsuario.SelectedValue = "1";
                        //        hfIdUsuario.Value = entAccesoUsuarios.IdAccesoUsuarioColaborador.ToString();
                        //        ddlTipoAcceso.SelectedValue = entAccesoUsuarios.TipoAcceso.ToString();
                        //        txtEmpleado.Text = entAccesoUsuarios.Empleado.Nombres;
                        //        txtUsuario.Text = entAccesoUsuarios.Usuario;
                        //        txtId.Text = entAccesoUsuarios.Empleado.NoColaborador.ToString();
                        //        txtContrasenia.Text = entAccesoUsuarios.Contrasenia;
                        //        ddlRol.SelectedValue = entAccesoUsuarios.Rol.IdRol.ToString();
                        //        ddlEstatus.SelectedValue = entAccesoUsuarios.Estatus.IdEstatus.ToString();
                        //        ddlRestablecerContrasenia.SelectedValue = "2";
                        //        RolUsuarios.Visible = true;
                        //        break;
                        //    case "2":
                        //        //Colaborador                     
                        //        entAccesoUsuarios = new BusAccesoUsuarios().ObtenerUsuarioColaborador(idKey);
                        //        //ddlEmpresa.SelectedValue = entAccesoUsuarios.Empleado.Empresa.IdEmpresa.ToString();
                        //        //ddlTipoUsuario.SelectedValue = "1";
                        //        hfIdUsuario.Value = entAccesoUsuarios.IdAccesoUsuarioColaborador.ToString();
                        //        ddlTipoAcceso.SelectedValue = entAccesoUsuarios.TipoAcceso.ToString();
                        //        txtEmpleado.Text = entAccesoUsuarios.Empleado.Nombres;
                        //        txtUsuario.Text = entAccesoUsuarios.Usuario;
                        //        txtId.Text = entAccesoUsuarios.Empleado.NoColaborador.ToString();
                        //        txtContrasenia.Text = entAccesoUsuarios.Contrasenia;
                        //        //ddlRol.SelectedValue = entAccesoUsuarios.Rol.IdRol.ToString();
                        //        ddlEstatus.SelectedValue = entAccesoUsuarios.Estatus.IdEstatus.ToString();
                        //        ddlRestablecerContrasenia.SelectedValue = "2";
                        //        RolUsuarios.Visible = false;
                        //        break;
                        //}
                        //PnlAlta.Visible = true;
                        //PnlAlta.Enabled = true;
                        //PnlBotones.Visible = true;
                        #endregion
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void ddlTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //if (ddlTipoUsuario.SelectedValue != "0")
                //{
                //    ObtenienEmpleadosUsuario();
                //    txtIdBusqueda.Enabled = true;
                //    txtNombreBusqueda.Enabled = true;
                //}
                //else {
                //    gvEmpleado.Visible = false;
                //    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //   "Seleccionar tipo de usuario.", TipoMensaje.MensajeAlerta, ImgNotificacion);
                //}
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //                   message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }



        protected void txtIdBusqueda_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ObtenienEmpleadosUsuario();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void txtNombreBusqueda_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ObtenienEmpleadosUsuario();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            //PnlMensaje.Visible = false;
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            //PnlMensaje.Visible = false;
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                //PnlMensaje.Visible = false;
                //string TipoUsuario = ddlTipoUsuario.SelectedValue;
                //bool restablecerContrasenia = (ddlRestablecerContrasenia.SelectedValue == "1") ? true : false;
                //int IdEmpresaBusqueda = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));

                int idKey = int.Parse(Session["keyIdEmpleado"].ToString());


                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        //REaliza conuslta para baja 
                        //int regreso = (ddlTipoUsuario.SelectedValue == "1") ? new BusAccesoUsuarios().EliminaUsuarioStaff(idKey, IdEmpresaBusqueda) : new BusAccesoUsuarios().EliminaUsuarioColaborador(idKey, IdEmpresaBusqueda);

                        //Reset the edit index.
                        //gvEmpleado.EditIndex = -1;
                        //Bind data to the GridView control.
                        ObtenienEmpleadosUsuario();

                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.BajaRegistro);
                        //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        //Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);

                        break;
                    case Acciones.Modificaciones:
                        EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["Usuario"];
                        //if (TipoUsuario == "1")
                        //{
                        //    new BusAccesoUsuarios().ActualizaUsuarioStaff(AccesoUsuario, restablecerContrasenia, TipoUsuario);
                        //}
                        //else
                        //{
                        //    new BusAccesoUsuarios().ActualizaUsuarioColaborador(AccesoUsuario, restablecerContrasenia, TipoUsuario);
                        //}
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                     //   MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                     //Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        limpiaControlesAlta();
                        LlenaInformacionDdl(IdEmpresa);
                        //LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                        //LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                        MostrarPaneles(false, false, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void gvEmpleado_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                //gvEmpleado.PageIndex = e.NewPageIndex;
                ObtenienEmpleadosUsuario();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //    message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        protected void DdlSubEmpresa_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlTipoUsuario.SelectedValue != "0")
            //{
            //    ObtenienEmpleadosUsuario();
            //}
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            try {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", " $(document).ready(function () {$('#exampleModalCenter').on('shown.bs.modal', function () {  $('#myInput').trigger('focus')  })  }); ", true);
                // ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "  function mostrar(){ document.getElementById('exampleModalCenter').style.display = 'block'; ", true);
                // ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "if ($('#exampleModalCenter').is(':show'))$('#precio1').show();	else	$('#precio1').hide(); ", true);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
