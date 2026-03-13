using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfAccesosADH : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        string message;
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            LlenarDdlEmpresas(DdlEmpresa, AccesoUsuario.Empleado.Empresa.IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                            DivEstatus.Visible = false;
                            MostrarPaneles(true, false, false);
                            MostrarBotones(true, true);
                            TituloModulo("ALTA");
                            break;
                        case Acciones.Baja:
                            LlenarDdlEmpresas(DdlEmpresaBusqueda, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresabusqueda, PnlSubEmpresaBusqueda, IdEmpresa);
                            LlenarGridRoles(IdEmpresa);
                            MostrarPaneles(false, true, false);
                            MostrarBotones(false, false);
                            TituloModulo("BAJA");
                            break;
                        case Acciones.Consulta:
                            LlenarDdlEmpresas(DdlEmpresaBusqueda, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresabusqueda, PnlSubEmpresaBusqueda, IdEmpresa);
                            LlenarGridRoles(IdEmpresa);
                            MostrarPaneles(false, true, false);
                            MostrarBotones(false, false);
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Modificaciones:
                            LlenarDdlEmpresas(DdlEmpresaBusqueda, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresabusqueda, PnlSubEmpresaBusqueda, IdEmpresa);
                            LlenarGridRoles(IdEmpresa);
                            MostrarPaneles(false, true, false);
                            MostrarBotones(false, false);
                            TituloModulo("MODIFICACIÓN");
                            break;
                    }
                }
                
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnPermisos_Click(object sender, EventArgs e)
        {
            try
            {
                string Rol = txtRol.Text;
                if (!string.IsNullOrEmpty(Rol))
                {
                    BtnPermisos.Enabled = false;
                    CrearArbolAccesos();
                    txtRol.Enabled = false;
                    PnlPermisos.Visible = true;
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        "El nombre del rol es obligatorio", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void TrvPrivilegios_TreeNodeCheckChanged(Object sender, TreeNodeEventArgs e)
        {
            try
            {
                TreeNode TrNode = (TreeNode)e.Node;
                ActivarNodosHijo(TrNode);
                ActivarNodosPadre(TrNode);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                if (BtnCancelar.Text == "Cancelar")
                {
                    if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Alta)
                    {
                        LimpiarControles();

                    }
                    else
                    {
                        TrvPrivilegios.Nodes.Clear();
                        MostrarPaneles(false, true, false);
                        MostrarBotones(false, false);
                    }
                }
                else
                {
                    TrvPrivilegiosConsulta.Nodes.Clear();
                    MostrarPaneles(false, true, false);
                    MostrarBotones(false, false);
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            try {
                EntRoles Roles = new EntRoles();

                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        Roles = ObtenerRol();
                        List<EntAccesoModulosRol> LstAccesoModulosRol = ObtenerAccesosModulosRol();
                        List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = ObtenerAccesosSubModulosRol();
                        List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = ObtenerAccesosOperacionesRol();
                        new BusAccesos().AgregarAccesosPorRol(Roles, LstAccesoModulosRol, LstAccesoSubModulosRol, LstAccesoOperacionesRol);
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        LimpiarControles();
                        break;
                    case Acciones.Modificaciones:
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        break;
                }
            }
            catch (Exception ex)
            {
                TrvPrivilegios.Nodes.Clear();
                PnlPermisos.Visible = false;
                txtRol.Enabled = true;
                BtnPermisos.Enabled = true;
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
               
            }
        }

        protected void BtnContraer_Click(object sender, EventArgs e)
        {
            try
            {
                if (BtnContraer.Text == "Expandir")
                {
                    TrvPrivilegios.ExpandAll();
                    BtnContraer.Text = "Contraer";
                }
                else
                {
                    TrvPrivilegios.CollapseAll();
                    BtnContraer.Text = "Expandir";
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                
            }
        }

        protected void BtnExpandir_Click(object sender, EventArgs e)
        {

        }

        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                PnlMensaje.Visible = false;
                GridViewRow row = GvRoles.SelectedRow;
                int IdRolBusqueda = Convert.ToInt32(Session["IdRol"]);
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        new BusRoles().EliminarEmpresa(IdRolBusqueda);
                        LlenarDdlEmpresas(DdlEmpresaBusqueda, IdEmpresa);
                        LlenarDdlSubEmpresas(DdlSubEmpresabusqueda, PnlSubEmpresaBusqueda, IdEmpresa);
                        LlenarGridRoles(IdEmpresa);
                        txtRolBusqueda.Text = string.Empty;
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.BajaRegistro);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        break;
                    case Acciones.Modificaciones:
                        EntRoles Rol = ObtenerRol();
                        List<EntAccesoModulosRol> LstAccesoModulosRol = ObtenerAccesosModulosRol();
                        List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = ObtenerAccesosSubModulosRol();
                        List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = ObtenerAccesosOperacionesRol();
                        new BusAccesos().ActualizarAccesosPorRol(Rol, LstAccesoModulosRol, LstAccesoSubModulosRol, LstAccesoOperacionesRol);
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        LimpiarControles();
                        LlenarGridRoles(IdEmpresa);
                        MostrarPaneles(false, true, false);
                        MostrarBotones(false, false);
                        break;
                }
                Session["IdRol"] = null;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnBuscarRoles_Click(object sender, EventArgs e)
        {
            try
            {
                string RolBusqueda = txtRolBusqueda.Text.Trim();
                ImagenesAccionesGrid(GvRoles, Accion);
                if (!string.IsNullOrEmpty(DdlSubEmpresabusqueda.SelectedValue))
                {

                    int IdSubEmpresa = Convert.ToInt32(DdlSubEmpresabusqueda.SelectedValue);
                    if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Baja)
                    {
                        GvRoles.DataSource = new BusRoles().ObtenerRolesActivosPorNombre(IdSubEmpresa, RolBusqueda);
                        GvRoles.DataBind();
                    }
                    else
                    {
                        List<EntRoles> list = new BusRoles().ObtenerRolesPorNombre(IdSubEmpresa, RolBusqueda);
                        if (list.Count == 0)
                        {
                            MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                            "No se encontró rol.", TipoMensaje.MensajeExcepcion, ImgNotificacion);
                        }
                        else
                        {
                            GvRoles.DataSource = list;
                            GvRoles.DataBind();
                        }
                    }
                }
                else
                {
                    if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Baja)
                    {
                        GvRoles.DataSource = new BusRoles().ObtenerRolesActivosPorNombre(IdEmpresa, RolBusqueda);
                        GvRoles.DataBind();
                    }
                    else
                    {
                        List<EntRoles> list = new BusRoles().ObtenerRolesPorNombre(IdEmpresa, RolBusqueda);
                        if (list.Count == 0)
                        {
                            MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                            "No se encontró rol.", TipoMensaje.MensajeExcepcion, ImgNotificacion);
                        }
                        else
                        {
                            GvRoles.DataSource = list;
                            GvRoles.DataBind();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void GvRoles_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GvRoles.PageIndex = e.NewPageIndex;
                int IdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresabusqueda.SelectedValue) ? Convert.ToInt32(DdlEmpresaBusqueda.SelectedValue) : Convert.ToInt32(DdlSubEmpresabusqueda.SelectedValue));
                LlenarGridRoles(IdEmpresa);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void GvRoles_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try
            {
                HiddenField hfIdRol = (HiddenField)GvRoles.Rows[e.NewSelectedIndex].FindControl("hfIdRol");
                int IdRolBusqueda = Convert.ToInt32(hfIdRol.Value);
                //hfRol.Value = IdRolBusqueda.ToString();
                Session["IdRol"] = IdRolBusqueda;

                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionEliminar);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        break;
                    case Acciones.Consulta:
                        EntRoles Rol = new BusRoles().ObtenerRolPorId(IdRolBusqueda);
                        LlenarControlesConsulta(Rol);
                        TrvPrivilegiosConsulta.ExpandAll();
                        MostrarPaneles(false, false, true);
                        MostrarBotones(false, true);
                        BtnCancelar.Text = "Realizar otra consulta";
                        break;
                    case Acciones.Modificaciones:
                        Rol = new BusRoles().ObtenerRolPorId(IdRolBusqueda);
                        LlenarControlesAlta(Rol);
                        DivEstatus.Visible = true;
                        PnlPermisos.Visible = true;
                        MostrarPaneles(true, false, false);
                        MostrarBotones(true, true);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        protected void DdlSubEmpresabusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string SubEmpresa = DdlSubEmpresabusqueda.SelectedValue;
                if (!string.IsNullOrEmpty(SubEmpresa))
                {
                    int IdsubEmpresa = Convert.ToInt32(DdlSubEmpresabusqueda.SelectedValue);
                    LlenarGridRoles(IdsubEmpresa);
                }
                else
                {
                    LlenarGridRoles(IdEmpresa);
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        private void CrearArbolAccesos()
        {
            try {
                string IdEmpresa = DdlEmpresa.SelectedValue;
                string IdSubEmpresa = DdlSubEmpresa.SelectedValue;
                List<EntAccesoOperacionesEmpresa> LstAccesoOperacionesEmpresa = new BusAccesos().ObtenerPrivilegiosPorEmpresa(IdEmpresa, IdSubEmpresa);

                if (LstAccesoOperacionesEmpresa.Count > 0)
                {
                    foreach (EntAccesoOperacionesEmpresa AccesoOperacionesEmpresa in LstAccesoOperacionesEmpresa)
                    {
                        string IdModulo = AccesoOperacionesEmpresa.SubModulo.Modulo.IdModulo.ToString();
                        string NombreModulo = AccesoOperacionesEmpresa.SubModulo.Modulo.DescModulo;

                        if (hfModulo.Value != IdModulo)
                        {
                            hfModulo.Value = IdModulo;
                            TreeNode TrvNodeModulos = new TreeNode();
                            TrvNodeModulos.Text = NombreModulo;
                            TrvNodeModulos.Value = IdModulo;

                            ObtenerSubModulosPorModulo(LstAccesoOperacionesEmpresa, IdModulo, TrvNodeModulos);

                            TrvPrivilegios.Nodes.Add(TrvNodeModulos);
                        }
                    }
                }
                else
                {
                    throw new ApplicationException("La empresa no cuenta con privilegios");
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerSubModulosPorModulo(List<EntAccesoOperacionesEmpresa> LstAccesoOperacionesEmpresa, string IdModuloPadre, TreeNode TrvModulos)
        {
            try {
                foreach (EntAccesoOperacionesEmpresa AccesoOperacionesEmpresaSubModulos in LstAccesoOperacionesEmpresa)
                {
                    string IdModuloHijo = AccesoOperacionesEmpresaSubModulos.SubModulo.Modulo.IdModulo.ToString();
                    string IdSubModulo = AccesoOperacionesEmpresaSubModulos.SubModulo.IdSubModulo.ToString();
                    string DescSubModulo = AccesoOperacionesEmpresaSubModulos.SubModulo.DescSubModulo;

                    if (IdModuloPadre == IdModuloHijo)
                    {
                        TreeNode TrvNodeSubModulos = new TreeNode();
                        TrvNodeSubModulos.Text = DescSubModulo;
                        TrvNodeSubModulos.Value = IdSubModulo;

                        ObtenerAccionesPorSubModulo(AccesoOperacionesEmpresaSubModulos, TrvNodeSubModulos);

                        TrvModulos.ChildNodes.Add(TrvNodeSubModulos);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerAccionesPorSubModulo(EntAccesoOperacionesEmpresa AccesoOperacionesEmpresa, TreeNode TrvSubModulos)
        {
            try {
                if (AccesoOperacionesEmpresa.Alta)
                {
                    TreeNode TrvNodeOperacionAlta = new TreeNode();
                    TrvNodeOperacionAlta.Text = "Alta";
                    TrvNodeOperacionAlta.Value = "1";
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionAlta);
                }

                if (AccesoOperacionesEmpresa.Baja)
                {
                    TreeNode TrvNodeOperacionBaja = new TreeNode();
                    TrvNodeOperacionBaja.Text = "Baja";
                    TrvNodeOperacionBaja.Value = "1";
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionBaja);
                }

                if (AccesoOperacionesEmpresa.Consulta)
                {
                    TreeNode TrvNodeOperacionConsulta = new TreeNode();
                    TrvNodeOperacionConsulta.Text = "Consulta";
                    TrvNodeOperacionConsulta.Value = "1";
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionConsulta);
                }

                if (AccesoOperacionesEmpresa.Modificacion)
                {
                    TreeNode TrvNodeOperacionModificacion = new TreeNode();
                    TrvNodeOperacionModificacion.Text = "Modificación";
                    TrvNodeOperacionModificacion.Value = "1";
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionModificacion);
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void MostrarPaneles(bool Alta, bool Busqueda, bool Consulta)
        {
            PnlAlta.Visible = Alta;
            PnlBusqueda.Visible = Busqueda;
            PnlConsulta.Visible = Consulta;
        }

        public void MostrarBotones(bool Guardar, bool Cancelar)
        {
            BtnGuardar.Visible = Guardar;
            BtnCancelar.Visible = Cancelar;
        }

        public void ActivarNodosHijo(TreeNode Node)
        {
            try {
                bool NodoSeleccionado = Node.Checked;
                if (Node.ChildNodes.Count > 0)
                {
                    foreach (TreeNode childNode in Node.ChildNodes)
                    {
                        childNode.Checked = NodoSeleccionado;
                        ActivarNodosHijo(childNode);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void ActivarNodosPadre(TreeNode Node)
        {
            try {
                bool NodoSeleccionado = Node.Checked;
                if (Node.Parent != null)
                {
                    Node.Parent.Checked = NodoSeleccionado;
                    foreach (TreeNode childNode in Node.Parent.ChildNodes)
                    {
                        if (childNode.Checked)
                        {
                            Node.Parent.Checked = childNode.Checked;
                        }
                        ActivarNodosPadre(Node.Parent);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoModulosRol> ObtenerAccesosModulosRol()
        {
            try {
                List<EntAccesoModulosRol> LstAccesoModulosRol = new List<EntAccesoModulosRol>();

                foreach (TreeNode Node in TrvPrivilegios.Nodes)
                {
                    EntAccesoModulosRol AccesoModulosRol = new EntAccesoModulosRol();
                    AccesoModulosRol.Modulo = new EntModulos();
                    AccesoModulosRol.Modulo.IdModulo = Convert.ToInt32(Node.Value);
                    AccesoModulosRol.AccesoModulo = Node.Checked;
                    LstAccesoModulosRol.Add(AccesoModulosRol);
                }
                return LstAccesoModulosRol;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoSubModulosRol> ObtenerAccesosSubModulosRol()
        {
            try {
                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new List<EntAccesoSubModulosRol>();
                foreach (TreeNode Node in TrvPrivilegios.Nodes)
                {
                    foreach (TreeNode Childnode in Node.ChildNodes)
                    {
                        EntAccesoSubModulosRol AccesoSubModulosRol = new EntAccesoSubModulosRol();
                        AccesoSubModulosRol.SubModulo = new EntSubModulos();
                        AccesoSubModulosRol.SubModulo.IdSubModulo = Convert.ToInt32(Childnode.Value);
                        AccesoSubModulosRol.AccesoSubModulo = Childnode.Checked;
                        LstAccesoSubModulosRol.Add(AccesoSubModulosRol);
                    }
                }
                return LstAccesoSubModulosRol;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoOperacionesRol> ObtenerAccesosOperacionesRol()
        {
            try {
                List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new List<EntAccesoOperacionesRol>();
                foreach (TreeNode Node in TrvPrivilegios.Nodes)
                {
                    foreach (TreeNode ChildNode in Node.ChildNodes)
                    {
                        EntAccesoOperacionesRol AccesoOperacionesRol = new EntAccesoOperacionesRol();
                        AccesoOperacionesRol.SubModulo = new EntSubModulos();
                        AccesoOperacionesRol.SubModulo.IdSubModulo = Convert.ToInt32(ChildNode.Value);

                        foreach (TreeNode GrandChildNode in ChildNode.ChildNodes)
                        {
                            if (GrandChildNode.Checked && GrandChildNode.Text == "Alta")
                            {
                                AccesoOperacionesRol.Alta = Convert.ToBoolean(GrandChildNode.Checked);
                            }

                            if (GrandChildNode.Checked && GrandChildNode.Text == "Baja")
                            {
                                AccesoOperacionesRol.Baja = Convert.ToBoolean(GrandChildNode.Checked);
                            }

                            if (GrandChildNode.Checked && GrandChildNode.Text == "Consulta")
                            {
                                AccesoOperacionesRol.Consulta = Convert.ToBoolean(GrandChildNode.Checked);
                            }

                            if (GrandChildNode.Checked && GrandChildNode.Text == "Modificación")
                            {
                                AccesoOperacionesRol.Modificacion = Convert.ToBoolean(GrandChildNode.Checked);
                            }
                        }
                        LstAccesoOperacionesRol.Add(AccesoOperacionesRol);
                    }
                }

                return LstAccesoOperacionesRol;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntRoles ObtenerRol()
        {
            try {
                EntRoles Rol = new EntRoles();
                Rol.IdRol = (Session["IdRol"] == null ? 0 : Convert.ToInt32(Session["IdRol"]));
                Rol.DescRol = txtRol.Text.Trim().ToUpper();
                Rol.Empresa = new EntEmpresas();
                Rol.Empresa.IdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));
                Rol.Estatus = Convert.ToInt32(ddlEstatus.SelectedValue);
                return Rol;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LimpiarControles()
        {
            try {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        TrvPrivilegios.Nodes.Clear();
                        PnlPermisos.Visible = false;
                        txtRol.Text = string.Empty;
                        txtRol.Enabled = true;
                        BtnPermisos.Enabled = true;
                        LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                        LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                        break;
                    case Acciones.Modificaciones:
                        TrvPrivilegios.Nodes.Clear();
                        PnlPermisos.Visible = false;
                        txtRol.Text = string.Empty;
                        txtRol.Enabled = true;
                        BtnPermisos.Enabled = true;
                        LlenarDdlEmpresas(DdlEmpresaBusqueda, IdEmpresa);
                        LlenarDdlSubEmpresas(DdlSubEmpresabusqueda, PnlSubEmpresa, IdEmpresa);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarGridRoles(int IdEmpresa)
        {
            try {
                ImagenesAccionesGrid(GvRoles, Accion);
                if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Baja)
                {
                    GvRoles.DataSource = new BusRoles().ObtenerRolesActivosPorEmpresa(IdEmpresa);
                }
                else
                {
                    GvRoles.DataSource = new BusRoles().ObtenerRolesPorEmpresa(IdEmpresa);
                }
                GvRoles.DataBind();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarControlesAlta(EntRoles Rol)
        {
            try {
                List<EntAccesoOperacionesRol> LstAccesoPrivilegiosRol = new BusAccesos().ObtenerPrivilegiosPorRol(Rol.IdRol);
                List<EntAccesoModulosRol> LstAccesoModulosRol = new BusAccesos().ObtenerAccesosModulosPorRol(Rol.IdRol);
                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new BusAccesos().ObtenerAccesosSubModulosPorRol(Rol.IdRol);
                LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresaBusqueda, IdEmpresa);
                ddlEstatus.SelectedValue = Rol.Estatus.ToString();
                if (ddlEstatus.SelectedValue == "1")
                {
                    ddlEstatus.Enabled = false;
                }

                if (!string.IsNullOrEmpty(DdlSubEmpresabusqueda.SelectedValue))
                {
                    DdlSubEmpresa.SelectedValue = Rol.Empresa.IdEmpresa.ToString();
                }
                DdlSubEmpresa.Enabled = false;

                txtRol.Text = Rol.DescRol;

                if (LstAccesoPrivilegiosRol.Count > 0)
                {
                    LlenarArbolAccesosPorRol(LstAccesoPrivilegiosRol, TrvPrivilegios);
                    LlenarPermisosAccesosModulosPorRol(LstAccesoModulosRol, LstAccesoSubModulosRol, TrvPrivilegios);
                    BtnPermisos.Visible = false;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarControlesConsulta(EntRoles Rol)
        {
            try {
                List<EntAccesoOperacionesRol> LstAccesoPrivilegiosRol = new BusAccesos().ObtenerPrivilegiosPorRol(Rol.IdRol);
                List<EntAccesoModulosRol> LstAccesoModulosRol = new BusAccesos().ObtenerAccesosModulosPorRol(Rol.IdRol);
                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new BusAccesos().ObtenerAccesosSubModulosPorRol(Rol.IdRol);
                lblEmpresaConsulta.Text = Rol.Empresa.DescEmpresa;
                lblRolConsulta.Text = Rol.DescRol;
                lblEstatusRolConsulta.Text = Rol.DescEstatus;
                LlenarArbolAccesosPorRol(LstAccesoPrivilegiosRol, TrvPrivilegiosConsulta);
                LlenarPermisosAccesosModulosPorRol(LstAccesoModulosRol, LstAccesoSubModulosRol, TrvPrivilegiosConsulta);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarArbolAccesosPorRol(List<EntAccesoOperacionesRol> LstAccesoPrivilegiosRol, TreeView TrvPrivilegios)
        {
            try {
                foreach (EntAccesoOperacionesRol AccesoOperacionesRol in LstAccesoPrivilegiosRol)
                {
                    string IdModulo = AccesoOperacionesRol.SubModulo.Modulo.IdModulo.ToString();
                    string NombreModulo = AccesoOperacionesRol.SubModulo.Modulo.DescModulo;

                    if (hfModulo.Value != IdModulo)
                    {
                        hfModulo.Value = IdModulo;
                        TreeNode TrvNodeModulos = new TreeNode();
                        TrvNodeModulos.Text = NombreModulo;
                        TrvNodeModulos.Value = IdModulo;

                        LlenarSubModulosAccesosPorRol(LstAccesoPrivilegiosRol, IdModulo, TrvNodeModulos);

                        TrvPrivilegios.Nodes.Add(TrvNodeModulos);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarSubModulosAccesosPorRol(List<EntAccesoOperacionesRol> LstAccesoPrivilegiosRol, string IdModuloPadre, TreeNode TrvNodeModulos)
        {
            try {
                foreach (EntAccesoOperacionesRol AccesoOperacionesRolSubModulos in LstAccesoPrivilegiosRol)
                {
                    string IdModuloHijo = AccesoOperacionesRolSubModulos.SubModulo.Modulo.IdModulo.ToString();
                    string IdSubModulo = AccesoOperacionesRolSubModulos.SubModulo.IdSubModulo.ToString();
                    string DescSubModulo = AccesoOperacionesRolSubModulos.SubModulo.DescSubModulo;

                    if (IdModuloPadre == IdModuloHijo)
                    {
                        TreeNode TrvNodeSubModulos = new TreeNode();
                        TrvNodeSubModulos.Text = DescSubModulo;
                        TrvNodeSubModulos.Value = IdSubModulo;

                        LlenarAccionesPorSubModuloPorRol(AccesoOperacionesRolSubModulos, TrvNodeSubModulos);

                        TrvNodeModulos.ChildNodes.Add(TrvNodeSubModulos);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarAccionesPorSubModuloPorRol(EntAccesoOperacionesRol AccesoOperacionesRol, TreeNode TrvSubModulos)
        {
            try {
                if (AccesoOperacionesRol.SubModulo.IdSubModulo != 1)
                {
                    TreeNode TrvNodeOperacionAlta = new TreeNode();
                    TrvNodeOperacionAlta.Text = "Alta";
                    TrvNodeOperacionAlta.Value = "1";
                    TrvNodeOperacionAlta.Checked = AccesoOperacionesRol.Alta;
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionAlta);
                }

                if (AccesoOperacionesRol.SubModulo.IdSubModulo != 1 && AccesoOperacionesRol.SubModulo.IdSubModulo != 8 && AccesoOperacionesRol.SubModulo.IdSubModulo != 9
                    && AccesoOperacionesRol.SubModulo.IdSubModulo != 12 && AccesoOperacionesRol.SubModulo.IdSubModulo != 13 && AccesoOperacionesRol.SubModulo.IdSubModulo != 14
                    && AccesoOperacionesRol.SubModulo.IdSubModulo != 15)
                {
                    TreeNode TrvNodeOperacionBaja = new TreeNode();
                    TrvNodeOperacionBaja.Text = "Baja";
                    TrvNodeOperacionBaja.Value = "1";
                    TrvNodeOperacionBaja.Checked = AccesoOperacionesRol.Baja;
                    TrvSubModulos.ChildNodes.Add(TrvNodeOperacionBaja);
                }

                TreeNode TrvNodeOperacionConsulta = new TreeNode();
                TrvNodeOperacionConsulta.Text = "Consulta";
                TrvNodeOperacionConsulta.Value = "1";
                TrvNodeOperacionConsulta.Checked = AccesoOperacionesRol.Consulta;
                TrvSubModulos.ChildNodes.Add(TrvNodeOperacionConsulta);

                TreeNode TrvNodeOperacionModificacion = new TreeNode();
                TrvNodeOperacionModificacion.Text = "Modificación";
                TrvNodeOperacionModificacion.Value = "1";
                TrvNodeOperacionModificacion.Checked = AccesoOperacionesRol.Modificacion;
                TrvSubModulos.ChildNodes.Add(TrvNodeOperacionModificacion);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarPermisosAccesosPorRol(List<EntAccesoOperacionesRol> LstAccesoPrivilegiosRol)
        {
            try {
                foreach (EntAccesoOperacionesRol AccesoOperacionesRol in LstAccesoPrivilegiosRol)
                {
                    string IdModulo = AccesoOperacionesRol.SubModulo.Modulo.IdModulo.ToString();
                    string NombreModulo = AccesoOperacionesRol.SubModulo.Modulo.DescModulo;

                    if (hfModulo.Value != IdModulo)
                    {
                        hfModulo.Value = IdModulo;
                        TreeNode TrvNodeModulos = new TreeNode();
                        TrvNodeModulos.Text = NombreModulo;
                        TrvNodeModulos.Value = IdModulo;

                        LlenarSubModulosAccesosPorRol(LstAccesoPrivilegiosRol, IdModulo, TrvNodeModulos);

                        TrvPrivilegiosConsulta.Nodes.Add(TrvNodeModulos);
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarPermisosAccesosModulosPorRol(List<EntAccesoModulosRol> LstAccesoModulosRol, List<EntAccesoSubModulosRol> LstAccesoSubModulosRol, TreeView TrvPrivilegios)
        {
            try {
                foreach (EntAccesoModulosRol AccesoModulosRol in LstAccesoModulosRol)
                {
                    string IdModulo = AccesoModulosRol.Modulo.IdModulo.ToString();
                    foreach (TreeNode Node in TrvPrivilegios.Nodes)
                    {
                        if (Node.Value == IdModulo)
                        {
                            Node.Checked = AccesoModulosRol.AccesoModulo;
                            LlenarPermisosAccesosSubModulosPorRol(LstAccesoSubModulosRol, Node);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarPermisosAccesosSubModulosPorRol(List<EntAccesoSubModulosRol> LstAccesoSubModulosRol, TreeNode Node)
        {
            try {
                foreach (EntAccesoSubModulosRol AccesoSubModulosRol in LstAccesoSubModulosRol)
                {
                    string IdSubModulo = AccesoSubModulosRol.SubModulo.IdSubModulo.ToString();
                    foreach (TreeNode childNode in Node.ChildNodes)
                    {
                        if (childNode.Value == IdSubModulo)
                        {
                            childNode.Checked = AccesoSubModulosRol.AccesoSubModulo;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }
    }
}