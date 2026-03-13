using System;
using System.Web.UI.WebControls;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System.Data;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfPiramideOrg : LlenaControles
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
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            MostrarPaneles(true, false, false);
                            LlenarDdlEmpresas(DdlEmpresa, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresa, PnlSubEmpresa, IdEmpresa);
                            trvCatalogo.Nodes.Clear();
                            CrearNodos(0, null, trvCatalogo);
                            trvCatalogo.ExpandAll();
                            TituloModulo("ALTA");
                            break;
                        case Acciones.Baja:
                            MostrarPaneles(false, true, true);
                            LlenarDdlEmpresas(DdlEmpresaConsulta, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresaConsulta, PnlSubEmpresa, IdEmpresa);
                            trvConsultaCatalogo.Nodes.Clear();
                            CrearNodos(0, null, trvConsultaCatalogo);
                            trvConsultaCatalogo.ExpandAll();
                            //Panel1.Visible = false;
                            TituloModulo("BAJA");
                            break;
                        case Acciones.Consulta:
                            MostrarPaneles(false, true, true);
                            LlenarDdlEmpresas(DdlEmpresaConsulta, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresaConsulta, PnlSubEmpresa, IdEmpresa);
                            trvConsultaCatalogo.Nodes.Clear();
                            CrearNodos(0, null, trvConsultaCatalogo);
                            trvConsultaCatalogo.ExpandAll();
                            //Panel1.Visible = false;
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Modificaciones:
                            MostrarPaneles(false, true, true);
                            LlenarDdlEmpresas(DdlEmpresaConsulta, IdEmpresa);
                            LlenarDdlSubEmpresas(DdlSubEmpresaConsulta, PnlSubEmpresa, IdEmpresa);
                            trvConsultaCatalogo.Nodes.Clear();
                            CrearNodos(0, null, trvConsultaCatalogo);
                            trvConsultaCatalogo.ExpandAll();
                          //  Panel1.Visible = false;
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


        protected void btnAgregarPadreNivel_Click(object sender, EventArgs e)
        {
            try
            {
                int sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));

                if (txtCatalogoPadre.Text.Trim() != "")
                {
                    EntNivelesEmpresa entNivelesEmpresa = new EntNivelesEmpresa(); //Se declara la entidad

                    entNivelesEmpresa.IdNivel = 0;
                    entNivelesEmpresa.DescNivel = txtCatalogoPadre.Text;
                    entNivelesEmpresa.IdNivelPadre = 0;
                    entNivelesEmpresa.Empresa = new EntEmpresas();
                    entNivelesEmpresa.Empresa.IdEmpresa = sIdEmpresa; //Harcodeado
                    entNivelesEmpresa.Estatus = 1;

                    //Genero Insert por primera vez
                    int regreso = new BusPiramideOrganizacional().InsertNivelEmpresa(entNivelesEmpresa);
                    trvCatalogo.Nodes.Clear();
                    CrearNodos(0, null, trvCatalogo);
                    trvCatalogo.ExpandAll();
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                   "Este campo no puede ir vacío", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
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

        protected void trvCatalogo_SelectedNodeChanged(object sender, EventArgs e)
        {
            try
            {
                //Obtengo el valor del nodo seleccionado
                txtNodoSelectValue.Text = trvCatalogo.SelectedNode.Value;
                txtNodoSeleccionado.Text = trvCatalogo.SelectedNode.Text;
                LimpiaCamposNivelEmpresa();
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

        protected void btnAgregarContenido_Click(object sender, EventArgs e)
        {
            try
            {
                int sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));

                if (txtContenido.Text.Trim() != "")
                {
                    EntNivelesEmpresa entNivelesEmpresa = new EntNivelesEmpresa();
                    entNivelesEmpresa.IdNivel = 0;
                    entNivelesEmpresa.DescNivel = txtContenido.Text;
                    entNivelesEmpresa.IdNivelPadre = int.Parse(txtNodoSelectValue.Text);
                    entNivelesEmpresa.Empresa = new EntEmpresas();
                    entNivelesEmpresa.Empresa.IdEmpresa = sIdEmpresa;
                    entNivelesEmpresa.Estatus = 1;
                    
                    //Genero Insert pora los hijos
                    int regreso = new BusPiramideOrganizacional().InsertNivelEmpresa(entNivelesEmpresa);
                    trvCatalogo.Nodes.Clear();
                    CrearNodos(0, null, trvCatalogo);
                    trvCatalogo.ExpandAll();
                    PanelSumodulo.Visible = false;
                    txtContenido.Text = string.Empty;
                    txtNodoSeleccionado.Text = string.Empty;
                    txtNodoSelectValue.Text = string.Empty;
                }
                else {

                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                     "Este campo no puede ir vacío", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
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

        protected void btnAgregarInformacionCatalogo_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNodoSelectValue.Text != "")
                {
                    PnlAgregaDetalleCatalogo.Visible = true;
                    int IndicePadre = int.Parse(txtNodoSelectValue.Text);

                    //Realiza consulta para obtneer el padre
                    int dtPadreNivel = new BusPiramideOrganizacional().ObtenerIdNivelPadre(IndicePadre);

                    //Se llena el dropdownlist
                    DataTable dtPadre = new BusPiramideOrganizacional().ObtenerCatNivelEmpresa(dtPadreNivel);
                    ddlPadre.DataTextField = "DescCatNivel";
                    ddlPadre.DataValueField = "IdCatNivel";
                    ddlPadre.Items.Clear();
                    ddlPadre.Items.Add(new ListItem("Seleccione: ", "0"));
                    ddlPadre.DataSource = dtPadre;
                    ddlPadre.DataBind();
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                    "Favor de seleccionar un nodo.", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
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

        protected void btnAgregarCatNivel_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDescripcion.Text.Trim() != "")
                {
                    EntCatNivelesEmpresa entCatNivelesEmpresa = new EntCatNivelesEmpresa();
                    entCatNivelesEmpresa.IdCatNivel = 0;
                    entCatNivelesEmpresa.DescCatNivel = txtDescripcion.Text;
                    entCatNivelesEmpresa.NivelEmpresa = new EntNivelesEmpresa();
                    entCatNivelesEmpresa.NivelEmpresa.IdNivel = int.Parse(txtNodoSelectValue.Text);
                    entCatNivelesEmpresa.IdCatNivelPadre = int.Parse(ddlPadre.SelectedValue);
                    entCatNivelesEmpresa.Estatus = 1;

                    int regreso = new BusPiramideOrganizacional().InsertaCatNivelEmpresa(entCatNivelesEmpresa);
                    LimpiaCamposCatNivelEmpresa();
                    btnAgregarInformacionCatalogo_Click(null, null);

                    PnlAgregaDetalleCatalogo.Visible = false;
                    //txtDescripcion.Text = string.Empty;
                    //txtNodoSelectValue.Text = string.Empty;
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                   "Este campo no puede ir vacío", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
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

        protected void btnTerminaListado_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiaCamposCatNivelEmpresa();
                PnlAgregaDetalleCatalogo.Visible = false;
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

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                PnlMensaje.Visible = false;
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        int idKey = Convert.ToInt32(Session["keyBorrar"]);
                        int regreso = new BusPiramideOrganizacional().EliminaCatNivelEmpresa(idKey);
                     
                        if (regreso == 1)
                        {
                            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.BajaRegistro);
                            MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                            Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                            //Reset the edit index.
                            gvModificacion.EditIndex = -1;
                            //Bind data to the GridView control.
                            BindDataGridView();
                        }
                   
                        break;
                    case Acciones.Consulta:
                        break;
                    case Acciones.Modificaciones:
                        break;
                }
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

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {

        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        break;
                    case Acciones.Consulta:
                        break;
                    case Acciones.Modificaciones:
                        break;
                }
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

        protected void trvConsultaCatalogo_SelectedNodeChanged(object sender, EventArgs e)
        {
            try
            {
                BindDataGridView();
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

        protected void gvModificacion_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                gvModificacion.EditIndex = e.NewEditIndex;
                int IndicePadre = int.Parse(trvConsultaCatalogo.SelectedNode.Value);

                BindDataGridView();

                string valor = gvModificacion.Rows[e.NewEditIndex].Cells[1].Text;
                //Realiza consulta para obtneer el padre
                int dtPadreNivel = new BusPiramideOrganizacional().ObtenerIdNivelPadre(IndicePadre);

                DropDownList ddlRelacion = (DropDownList)gvModificacion.Rows[e.NewEditIndex].FindControl("ddlRelacionGrid");
                DataTable dtPadreRelacion = new BusPiramideOrganizacional().ObtenerCatNivelRelacionEmpresa(dtPadreNivel);

                ddlRelacion.DataSource = dtPadreRelacion;
                ddlRelacion.DataTextField = "DescCatNivel";
                ddlRelacion.DataValueField = "IdCatNivel";
                ddlRelacion.Items.Clear();
                ddlRelacion.DataBind();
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

        protected void gvModificacion_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {

                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionEliminar);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                int idKey = int.Parse(gvModificacion.DataKeys[e.RowIndex].Value.ToString());
                Session["keyBorrar"] = idKey;
                //int regreso = new BusPiramideOrganizacional().EliminaCatNivelEmpresa(idKey);
       
                ////Reset the edit index.
                //gvModificacion.EditIndex = -1;
                ////Bind data to the GridView control.
                //BindDataGridView();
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

        protected void gvModificacion_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                //Actualiza  Obtengo la información     

                TextBox txtDescripcionU = (TextBox)gvModificacion.Rows[e.RowIndex].FindControl("txtDescripcionGrid");
                DropDownList ddlRelacionU = (DropDownList)gvModificacion.Rows[e.RowIndex].FindControl("ddlRelacionGrid");
                int idKey = int.Parse(gvModificacion.DataKeys[e.RowIndex].Value.ToString());

                //Actualiza Registro
                int ddlValor = 0;
                EntCatNivelesEmpresa entCatNivelesEmpresa = new EntCatNivelesEmpresa();
                entCatNivelesEmpresa.IdCatNivel = idKey;
                entCatNivelesEmpresa.DescCatNivel = txtDescripcionU.Text;
                entCatNivelesEmpresa.NivelEmpresa = new EntNivelesEmpresa();
                entCatNivelesEmpresa.NivelEmpresa.IdNivel = 0;
                if (ddlRelacionU.SelectedValue.ToString() != "")
                {
                    ddlValor = int.Parse(ddlRelacionU.SelectedValue);
                }

                entCatNivelesEmpresa.IdCatNivelPadre = ddlValor;
                entCatNivelesEmpresa.Estatus = 1;

                int regreso = new BusPiramideOrganizacional().ActualizaCatNivelEmpresa(entCatNivelesEmpresa);

                //Reset the edit index.
                gvModificacion.EditIndex = -1;
                //Bind data to the GridView control.
                BindDataGridView();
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

        protected void gvModificacion_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvModificacion.EditIndex = -1;
                //Bind data to the GridView control.
                BindDataGridView();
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

        public void MostrarPaneles(bool Alta, bool Busqueda, bool Consulta)
        {
            PnlAlta.Visible = Alta;
            PnlBusqueda.Visible = Busqueda;
            PnlConsulta.Visible = Consulta;
        }

        private void CrearNodos(int indicePadre, TreeNode nodePadre, TreeView trvPadre)
        {
            try {
                int sIdEmpresa = 0;
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresa.SelectedValue) ? Convert.ToInt32(DdlEmpresa.SelectedValue) : Convert.ToInt32(DdlSubEmpresa.SelectedValue));

                        break;
                    case Acciones.Baja:
                        sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresaConsulta.SelectedValue) ? Convert.ToInt32(DdlEmpresaConsulta.SelectedValue) : Convert.ToInt32(DdlSubEmpresaConsulta.SelectedValue));

                        break;
                    case Acciones.Consulta:
                        sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresaConsulta.SelectedValue) ? Convert.ToInt32(DdlEmpresaConsulta.SelectedValue) : Convert.ToInt32(DdlSubEmpresaConsulta.SelectedValue));

                        break;
                    case Acciones.Modificaciones:
                        sIdEmpresa = (string.IsNullOrEmpty(DdlSubEmpresaConsulta.SelectedValue) ? Convert.ToInt32(DdlEmpresaConsulta.SelectedValue) : Convert.ToInt32(DdlSubEmpresaConsulta.SelectedValue));

                        break;
                }

                DataTable dataViewHijos = new DataTable();
                dataViewHijos = new BusPiramideOrganizacional().ObtenerNivelEmpresa(sIdEmpresa, indicePadre);

                if (dataViewHijos.Rows.Count != 0)
                {
                    // Agregar al TreeView los nodos Hijos que se han obtenido en el DataView.
                    for (int i = 0; i < dataViewHijos.Rows.Count; i++)
                    {
                        TreeNode nuevoNodo = new TreeNode();
                        nuevoNodo.Text = dataViewHijos.Rows[i]["DescNivel"].ToString().Trim();
                        nuevoNodo.Value = dataViewHijos.Rows[i]["IdNivel"].ToString().Trim();

                        // si el parámetro nodoPadre es nulo es porque es la primera llamada, son los Nodos
                        // del primer nivel que no dependen de otro nodo.
                        if (nodePadre == null)
                        {
                            trvPadre.Nodes.Add(nuevoNodo);
                        }
                        else
                        {
                            // se añade el nuevo nodo al nodo padre.
                            nodePadre.ChildNodes.Add(nuevoNodo);
                        }

                        // Llamada recurrente al mismo método para agregar los Hijos del Nodo recién agregado.(REcursividad)
                        CrearNodos(int.Parse(dataViewHijos.Rows[i]["IdNivel"].ToString()), nuevoNodo, trvPadre);
                    }
                    CatalogoInicio.Visible = false;
                    btnAgregarInformacionCatalogo.Visible = true;
                    btnAgregarSubmodulos.Visible = true;
                }
                else {
                    CatalogoInicio.Visible = true;
                    btnAgregarInformacionCatalogo.Visible = false;
                    btnAgregarSubmodulos.Visible = false;
                    //trvPadre.Nodes.Clear();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void BindDataGridView()
        {
            try {
                gvNivelCatalogo.Visible = false;
                gvModificacion.Visible = false;
                int IndicePadre = int.Parse(trvConsultaCatalogo.SelectedNode.Value);

                DataTable dtPadre = new BusPiramideOrganizacional().ObtenerCatNivelEmpresa(IndicePadre);
                //Realiza consulta para obtneer el padre
                int dtPadreNivel = new BusPiramideOrganizacional().ObtenerIdNivelPadre(IndicePadre);

                DataTable dtPadreRelacion = new BusPiramideOrganizacional().ObtenerCatNivelRelacionEmpresa(dtPadreNivel);

                DataTable dtCatalogo = new DataTable();
                dtCatalogo.Columns.Add("Id");
                dtCatalogo.Columns.Add("Nivel");
                dtCatalogo.Columns.Add("Relación");

                for (int i = 0; i < dtPadre.Rows.Count; i++)
                {
                    DataRow row = dtCatalogo.NewRow();
                    int rowPadre = int.Parse(dtPadre.Rows[i]["IdCatNivelPadre"].ToString());

                    if (dtPadreNivel != 0)
                    {
                        DataRow[] foundRows = dtPadreRelacion.Select("IdCatNivel =" + rowPadre);
                        if (foundRows.Length > 0)
                        {
                            row["Relación"] = foundRows[0][1].ToString();
                        }
                        else { row["Relación"] = ""; }

                    }
                    else
                    {
                        row["Relación"] = "";
                    }

                    row["Id"] = dtPadre.Rows[i]["IdCatNivel"].ToString();
                    row["Nivel"] = dtPadre.Rows[i]["DescCatNivel"].ToString();


                    dtCatalogo.Rows.Add(row);
                }



                if (Accion == "3")
                {
                    gvNivelCatalogo.Visible = true;
                    gvNivelCatalogo.DataSource = dtCatalogo;
                    gvNivelCatalogo.DataBind();

                }
                else
                {
                    gvModificacion.Visible = true;
                    gvModificacion.DataSource = dtCatalogo;
                    gvModificacion.DataBind();

                    if (Accion == "4")
                    {

                        gvModificacion.Columns[2].Visible = false;
                    }
                    else if (Accion == "2")
                    {
                        gvModificacion.Columns[3].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void LimpiaCamposCatNivelEmpresa()
        {
            txtDescripcion.Text = string.Empty;
            ddlPadre.Items.Clear();
        }

        protected void LimpiaCamposNivelEmpresa()
        {
            txtContenido.Text = string.Empty;
        }

        protected void btnAgregarSubmodulos_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNodoSelectValue.Text != "")
                {
                    PanelSumodulo.Visible = true;
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                            "Favor de seleccionar un nodo.", TipoMensaje.MensajeAlerta, ImgNotificacion);
                }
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

        protected void DdlSubEmpresa_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                trvCatalogo.Nodes.Clear();
                CrearNodos(0, null, trvCatalogo);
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

        protected void btnCancelarContenido_Click(object sender, EventArgs e)
        {
            PanelSumodulo.Visible = false;
        }

        protected void btnCancelarCarNivel_Click(object sender, EventArgs e)
        {
            PnlAgregaDetalleCatalogo.Visible = false;
        }

        protected void DdlSubEmpresaConsulta_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                trvConsultaCatalogo.Nodes.Clear();
                if (Accion == "1")
                {
                    CrearNodos(0, null, trvCatalogo);
                }
                else
                {
                    CrearNodos(0, null, trvConsultaCatalogo);
                }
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
    }
}