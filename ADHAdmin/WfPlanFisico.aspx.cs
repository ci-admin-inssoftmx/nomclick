using System;


namespace ADHAdmin
{
    public partial class WfPlanFisico : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                ObtenerSesionesModulo();
                ObtenerTituloModulo();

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
                        TituloModulo("MODIFICACION");
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        //public void LlenarGridViewPlanFisico(int IdCatTipoActividadDeportiva)
        //{
        //    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
        //    List<EntPlanFisico> ListPlanFisico = new BusPlanFisico().GetListPhysicalPlan(IdCatTipoActividadDeportiva, EntMedico.Empleado.Empresa.IdEmpresa);

        //    if (ListPlanFisico.Count > 0)
        //    {
        //        ImagenesAccionesGrid(GvPlanesFisicos, Accion);
        //        GvPlanesFisicos.DataSource = ListPlanFisico;
        //        GvPlanesFisicos.DataBind();
        //    }
        //}
        ////public List<EntActividadesDeportivas> GenerateSportActivites()
        ////{
        ////    phActividadesDeportivas.Controls.Clear();
        ////    LiteralControl LiteralInnerHTML = new LiteralControl();
        ////    LiteralInnerHTML.Text = "<div class='col-md-12 modal-fisico'>";
        ////    phActividadesDeportivas.Controls.Add(LiteralInnerHTML);
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

        ////    List<EntActividadesDeportivas> ListActividadesDeportivas = new BusActividadesDeportivas().ListActividadesDeportivasActivas(Convert.ToInt32(Session["IdTipoActividadDeportiva"]), EntMedico.Empleado.Empresa.IdEmpresa);


        ////    foreach (var item in ListActividadesDeportivas)
        ////    {
        ////        LiteralInnerHTML = new LiteralControl();
        ////        LiteralInnerHTML.Text += "<div class=' planes-fisico-item'>";
        ////        phActividadesDeportivas.Controls.Add(LiteralInnerHTML);



        ////        HiddenField hidCheckValue = new HiddenField();
        ////        hidCheckValue.ID = "hidCheckBoxValue" + item.IdActividadDeportiva;
        ////        hidCheckValue.Value = item.IdActividadDeportiva.ToString();
        ////        phActividadesDeportivas.Controls.Add(hidCheckValue);

        ////        Image ImgActividadFisica = new Image();
        ////        ImgActividadFisica.ID = "ImgActividadDeportiva " + item.IdActividadDeportiva;
        ////        ImgActividadFisica.AlternateText = item.DescImagen;
        ////        GetImageActividad(ImgActividadFisica, TipoImagen.ImagenActividadDeportiva, item.IdActividadDeportiva, "2");
        ////        phActividadesDeportivas.Controls.Add(ImgActividadFisica);

        ////        CheckBox Checkbox = new CheckBox();
        ////        Checkbox.ID = "CheckBox" + item.IdActividadDeportiva;
        ////        Checkbox.Text = item.NombreActividadDeportiva;
        ////        phActividadesDeportivas.Controls.Add(Checkbox);

        ////        LiteralInnerHTML = new LiteralControl();
        ////        LiteralInnerHTML.Text += "</div>";
        ////        phActividadesDeportivas.Controls.Add(LiteralInnerHTML);
        ////    }

        ////    LiteralInnerHTML = new LiteralControl();
        ////    LiteralInnerHTML.Text += "</div>";
        ////    phActividadesDeportivas.Controls.Add(LiteralInnerHTML);

        ////    return ListActividadesDeportivas;


        ////}

        //public void GenerarConsultaPlanFisico(int IdPlanFisico)
        //{
        //    string Name = string.Empty;
        //    List<EntActividadesDeportivas> ListActividadesPorPlanFisico = new BusActividadesFisicasPorPlan().GetActividadesFisicasPorPlan(IdPlanFisico);
        //    EntPlanFisico PlanFisico = new BusPlanFisico().GetPlanFisicoPorId(IdPlanFisico);
        //    phConsultaInfoDet.Controls.Clear();

        //    LiteralControl LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='c-ext'>  
        //                                      <div class='row'>
        //                                           <div class='col-md-3'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    foreach (var item in ListActividadesPorPlanFisico)
        //    {

        //        LiteralHtmlConsulta = new LiteralControl();
        //        LiteralHtmlConsulta.Text = "<div class='planes-consulta'>";
        //        phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //        Image ImagenActividad = new Image();
        //        GetImageActividad(ImagenActividad, TipoImagen.ImagenActividadDeportiva, item.IdActividadDeportiva, "2");
        //        ImagenActividad.Height = 80;
        //        ImagenActividad.Width = 80;
        //        phConsultaInfoDet.Controls.Add(ImagenActividad);

        //        Label lbltextActividad = new Label();
        //        lbltextActividad.Text = item.NombreActividadDeportiva;
        //        phConsultaInfoDet.Controls.Add(lbltextActividad);

        //        LiteralHtmlConsulta = new LiteralControl();
        //        LiteralHtmlConsulta.Text = "</div>";
        //        phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    }

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='col-md-4'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='planes-consulta-item'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    Label lblNombrePlan = new Label();
        //    lblNombrePlan.Text = "Nombre del plan fisico";
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = PlanFisico.DescPlanFisico;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='planes-consulta-item'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = "Fecha inicio";
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = PlanFisico.FechaFin;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='planes-consulta-item'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = "Fecha fin";
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = PlanFisico.FechaFin;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='planes-consulta-item'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = "Tipo de filtro:";
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='planes-consulta-item'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);


        //    if (PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico == "Genero")
        //    {
        //        if (PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico == 0)
        //        {
        //            Name = "Femenino.";
        //        }
        //        else {
        //            Name = "Masculino.";
        //        }
        //    }
        //    else if (PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico == "Riesgo")
        //    {
        //        switch (PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico)
        //        {
        //            case 1:
        //                Name = "Alto";
        //                break;
        //            case 2:
        //                Name = "Medio";
        //                break;
        //            case 3:
        //                Name = "Bajo";
        //                break;
        //            case 4:
        //                Name = "Todos";
        //                break;
        //        }
        //    }
        //    else if (PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico == "Empleado")
        //    {
        //        int IdEmpleado = GetIdEmpleado(IdPlanFisico);
        //        EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(IdEmpleado);
        //        Name = Empleado.NombreCompletoEmpleado;
        //    }

        //    lblNombrePlan = new Label();
        //    lblNombrePlan.Text = Name;
        //    phConsultaInfoDet.Controls.Add(lblNombrePlan);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);

        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>
        //                                    </div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"<div class='centrado'>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //    Button btnOtraConsulta = new Button();
        //    btnOtraConsulta.ID = "btnOtraConsultaC";
        //    //btnOtraConsulta.Click += new EventHandler(btnOtraConsulta_Click);
        //    btnOtraConsulta.CssClass = "btn btn-primary";
        //    btnOtraConsulta.Click += btnOtraConsulta_Click;
        //    btnOtraConsulta.Text = "Realizar otra consulta";
        //    btnOtraConsulta.Command += btnOtraConsulta_Click;
        //    phConsultaInfoDet.Controls.Add(btnOtraConsulta);


        //    LiteralHtmlConsulta = new LiteralControl();
        //    LiteralHtmlConsulta.Text = @"</div>";
        //    phConsultaInfoDet.Controls.Add(LiteralHtmlConsulta);


        //}

        //public void GetImageActividad(Image ImageButtonActividad, string TipoImagen, int IdImage, string IdTipoImagen)
        //{
        //    ImageButtonActividad.ImageUrl = "~/WfImagenes.aspx?Id=" + IdImage + "&TipoImagen=" + TipoImagen + "&IdActividadImagen=" + IdTipoImagen;
        //}
        //public void LlenarDdlTipoDeFiltro(DropDownList TipoDeFiltro)
        //{
        //    List<EntCatTipoFiltroPlanFisico> ListTipoFiltro = new BusCatTipoFiltroPlanFisico().GetCatTipoFiltroPlanFisico();
        //    TipoDeFiltro.Items.Clear();
        //    TipoDeFiltro.Items.Add(new ListItem("Seleccione", "0"));

        //    if (ListTipoFiltro.Count != 0)
        //    {
        //        TipoDeFiltro.DataValueField = "IdCatTipoFiltroPlanFisico";
        //        TipoDeFiltro.DataTextField = "DescTipoFiltroPlanFisico";
        //        TipoDeFiltro.DataSource = ListTipoFiltro;
        //        TipoDeFiltro.DataBind();

        //    }

        //    //GenerateSportActivites();
        //}

        //public void LLenarDdlTipoRiesgo(DropDownList TipoDeFiltro)
        //{
        //    List<EntCatTipoRiesgo> ListTipoFiltro = new BusCatTipoRiesgo().GetCatTipoFiltroPlanFisico();
        //    TipoDeFiltro.Items.Clear();
        //    TipoDeFiltro.Items.Add(new ListItem("Seleccione", ""));

        //    if (ListTipoFiltro.Count != 0)
        //    {
        //        TipoDeFiltro.DataValueField = "IdCatTipoRiesgo";
        //        TipoDeFiltro.DataTextField = "DescCatTipoRiesgo";
        //        TipoDeFiltro.DataSource = ListTipoFiltro;
        //        TipoDeFiltro.DataBind();
        //        TipoDeFiltro.SelectedValue = "";

        //    }
        //}

        //public void LlenaDdlGenero(DropDownList TipoGenero)
        //{
        //    TipoGenero.Items.Clear();
        //    TipoGenero.Items.Add(new ListItem("Seleccione", ""));
        //    TipoGenero.Items.Add(new ListItem("Masculino", "1"));
        //    TipoGenero.Items.Add(new ListItem("Femenino", "0"));
        //}

        //public EntPlanFisico LlenarEntPlanFisico()
        //{

        //    EntPlanFisico PlanFisico = new EntPlanFisico();
        //    PlanFisico.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();
        //    PlanFisico.Empresa = new EntEmpresas();
        //    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

        //    //PlanFisico.DescPlanFisico = txtNombrePlanFisico.Text;
        //    PlanFisico.FechaInicio = txtFechaInicio.Text;
        //    PlanFisico.FechaFin = txtFechaFin.Text;
        //    //PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = Convert.ToInt32(ddlTipoDeFiltro.SelectedValue);
        //    PlanFisico.IdTipoPlanFisico = Convert.ToInt32(Session["IdTipoActividadDeportiva"]);
        //    PlanFisico.Empresa.IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;

        //    //if (ddlTipoDeRiesgo.SelectedValue != string.Empty)
        //    //{
        //    //    PlanFisico.IdTipoRiesgoGenero = Convert.ToInt32(ddlTipoDeRiesgo.SelectedValue);
        //    //}

        //    return PlanFisico;
        //}

        ////public List<EntActividadesFisicasPorPlan> LlenarEntActividadesFisicasPorPlan(int IdPlanFisico)
        ////{
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

        ////    List<EntActividadesDeportivas> ListActividadesDeportivas = new BusActividadesDeportivas().ListActividadesDeportivasActivas(Convert.ToInt32(Session["IdTipoActividadDeportiva"]), EntMedico.Empleado.Empresa.IdEmpresa);
        ////    List<EntActividadesFisicasPorPlan> ListActividadesFisicasPorPlan = new List<EntActividadesFisicasPorPlan>();


        ////    foreach (var item in ListActividadesDeportivas)
        ////    {

        ////        EntActividadesFisicasPorPlan Actividad = new EntActividadesFisicasPorPlan();
        ////        CheckBox CheckBoxItem = new CheckBox();
        ////        HiddenField CheckSelectedValue = new HiddenField();

        ////        CheckBoxItem = (CheckBox)phActividadesDeportivas.FindControl("CheckBox" + item.IdActividadDeportiva);
        ////        CheckSelectedValue = (HiddenField)phActividadesDeportivas.FindControl("hidCheckBoxValue" + item.IdActividadDeportiva);

        ////        if (CheckBoxItem.Checked == true)
        ////        {
        ////            Actividad.IdActividadFisicaPorPlan = Convert.ToInt32(CheckSelectedValue.Value);
        ////            Actividad.IdPlanFisico = IdPlanFisico;
        ////            ListActividadesFisicasPorPlan.Add(Actividad);
        ////        }
        ////    }

        ////    return ListActividadesFisicasPorPlan;
        ////}
        //public void MostrarPaneles(bool PaginaInicial, bool Alta, bool Consulta, bool ConsultaDet)
        //{
        //    pnlPaginaInicial.Visible = PaginaInicial;
        //    pnlAltaPlanFisico.Visible = Alta;
        //    pnlConsulta.Visible = Consulta;
        //    pnlConsultaInfoDet.Visible = ConsultaDet;

        //}
        ////protected void ImgButtonActividadGrupal_Click(object sender, ImageClickEventArgs e)
        ////{
        ////    Session["IdTipoActividadDeportiva"] = "1";
        ////    int IdCatTipoActividadDeportiva = Convert.ToInt32(Session["IdTipoActividadDeportiva"]);
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
        ////    List<EntPlanFisico> ListPlanFisico = new BusPlanFisico().GetListPhysicalPlan(IdCatTipoActividadDeportiva, EntMedico.Empleado.Empresa.IdEmpresa);

        ////    List<EntActividadesDeportivas> ListActividadesDeportivas;

        ////    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        ////    {
        ////        case Acciones.Alta:
        ////            ListActividadesDeportivas = GenerateSportActivites();
        ////            if (ListActividadesDeportivas.Count > 0)
        ////            {
        ////                MostrarPaneles(false, true, false, false);
        ////            }
        ////            else {
        ////                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, "Ingrese una actividad primero.", TipoMensaje.MensajeAlerta, ImgNotificacion);
        ////            }
        ////            break;
        ////        case Acciones.Baja:
        ////        case Acciones.Consulta:
        ////        case Acciones.Modificaciones:
        ////            if (ListPlanFisico.Count > 0)
        ////            {
        ////                LlenarGridViewPlanFisico(IdCatTipoActividadDeportiva);
        ////                MostrarPaneles(false, false, true, false);
        ////            }
        ////            else {
        ////                MostrarPaneles(true, false, false, false);
        ////                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, "No existen planes físicos.", TipoMensaje.MensajeAlerta, ImgNotificacion);
        ////            }
        ////            break;
        ////    }
        ////}

        //protected void ImgButtonActividadPersonal_Click(object sender, ImageClickEventArgs e)
        //{
        //    Session["IdTipoActividadDeportiva"] = "2";
        //    int IdCatTipoActividadDeportiva = Convert.ToInt32(Session["IdTipoActividadDeportiva"]);
        //    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
        //    List<EntPlanFisico> ListPlanFisico = new BusPlanFisico().GetListPhysicalPlan(IdCatTipoActividadDeportiva, EntMedico.Empleado.Empresa.IdEmpresa);
        //    List<EntActividadesDeportivas> ListActividadesDeportivas;

        //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //    {
        //        case Acciones.Alta:
        //            //ListActividadesDeportivas = GenerateSportActivites();
        //            //if (ListActividadesDeportivas.Count > 0)
        //            //{
        //            //    MostrarPaneles(false, true, false, false);
        //            //}
        //            //else {
        //            //    MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, "Ingrese una actividad primero.", TipoMensaje.MensajeAlerta, ImgNotificacion);
        //            //}
        //            break;
        //        case Acciones.Baja:
        //        case Acciones.Consulta:
        //        case Acciones.Modificaciones:
        //            if (ListPlanFisico.Count > 0)
        //            {
        //                MostrarPaneles(false, false, true, false);
        //                LlenarGridViewPlanFisico(IdCatTipoActividadDeportiva);
        //            }
        //            else {
        //                MostrarPaneles(true, false, false, false);
        //                //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, "No existen planes físicos.", TipoMensaje.MensajeAlerta, ImgNotificacion);
        //            }
        //            break;
        //    }
        //}

        //protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        //{
        //    int LineasAfectadas = 0;

        //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //    {
        //        case Acciones.Alta:
        //            OcultaPanelFormulario(true, false);
        //            break;
        //        case Acciones.Baja:
        //            LineasAfectadas = DeletePhysicalPlan(Convert.ToInt32(hidIdPlanFisico.Value));
        //            if (LineasAfectadas > 0)
        //            {
        //                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.BajaRegistro);
        //                //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
        //            }
        //            break;
        //        case Acciones.Consulta:
        //            break;
        //        case Acciones.Modificaciones:
        //            if (hidIdPlanFisico.Value != "0")
        //            {
        //                //LineasAfectadas = InsertDeleteActividadesDeportivas(Convert.ToInt32(hidIdPlanFisico.Value));

        //                if (LineasAfectadas > 0)
        //                {
        //                    Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
        //                    //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
        //                }
        //            }
        //            break;
        //        default:
        //            break;
        //    }
        //}

        //protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        //{
        //    //pnlMensaje.Visible = false;
        //}

        //protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        //{

        //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //    {
        //        case Acciones.Baja:
        //            MostrarPaneles(true, false, false, false);
        //            break;
        //        case Acciones.Modificaciones:
        //            MostrarPaneles(true, false, false, false);
        //            break;
        //    }
        //    //pnlMensaje.Visible = false;
        //}


        //public int DeletePhysicalPlan(int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisico().DeletePhysicalPlan(IdPlanFisico);
        //    return LineasAfectadas;
        //}
        //protected void ddlTipoDeFiltro_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //try
        //    //{
        //    //    if (ddlTipoDeFiltro.SelectedValue != "0")
        //    //    {
        //    //        switch (Convert.ToInt32(ddlTipoDeFiltro.SelectedValue))
        //    //        {
        //    //            case 1:
        //    //                OcultaPanelFormulario(true, false);
        //    //                LLenarDdlTipoRiesgo(ddlTipoDeRiesgo);
        //    //                break;
        //    //            case 2:
        //    //                OcultaPanelFormulario(true, false);
        //    //                LlenaDdlGenero(ddlTipoDeRiesgo);
        //    //                break;
        //    //            case 3:
        //    //                OcultaPanelFormulario(false, true);
        //    //                break;
        //    //        }
        //    //    }
        //    //}
        //    //catch (Exception ex)
        //    //{

        //    //    throw new ApplicationException(ex.Message);
        //    //}
        //}

        //public void OcultaPanelFormulario(bool TipoDeRiesgo, bool Busqueda)
        //{
        //    pnlDdlTipoRiesgo.Visible = TipoDeRiesgo;
        //    //pnlCargarColaborador.Visible = Busqueda;
        //}

        //protected void btnAceptar_Click(object sender, EventArgs e)
        //{
        //    //pnlMensaje.Visible = false;
        //}

        //protected void btnCancelar_Click(object sender, EventArgs e)
        //{
        //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //    {
        //        case Acciones.Alta:
        //            MostrarPaneles(true, false, false, false);
        //            //LimpiarCampos();
        //            break;
        //        case Acciones.Modificaciones:
        //            MostrarPaneles(true, false, false, false);
        //            break;
        //    }

        //}


        ////public bool IsDataValid()
        ////{
        ////    DateTime DateNow = DateTime.Now;
        ////    DateTime FechaInicio;
        ////    DateTime FechaFin;
        ////    bool Flag = true;


        ////    if (string.IsNullOrEmpty(txtNombrePlanFisico.Text))
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("El campo nombre no puede estar vacío.");
        ////    }

        ////    if (!(ddlTipoDeFiltro.SelectedValue != "0"))
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("Seleccione tipo filtro.");
        ////    }

        ////    if (ddlTipoDeRiesgo.Visible == true)
        ////    {
        ////        if (!(ddlTipoDeRiesgo.SelectedValue != ""))
        ////        {
        ////            Flag = false;
        ////            throw new ApplicationException("Seleccione tipo de riesgo.");
        ////        }
        ////    }
        ////    else if (!(Session["ListaColaborador"] != null))
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("Debes cargar un colaborador.");

        ////    }

        ////    if (string.IsNullOrEmpty(txtFechaInicio.Text))
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("Debe seleccionar una fecha Inicio.");
        ////    }
        ////    else {
        ////        FechaInicio = Convert.ToDateTime(txtFechaInicio.Text);
        ////    }

        ////    if (string.IsNullOrEmpty(txtFechaFin.Text))
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("Debe seleccionar una fecha fin");
        ////    }
        ////    else {
        ////        FechaFin = Convert.ToDateTime(txtFechaFin.Text);
        ////    }

        ////    if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Alta)
        ////    {
        ////        if (DateTime.Compare(FechaInicio.Date, DateNow.Date) < 0)
        ////        {
        ////            Flag = false;
        ////            throw new ApplicationException("La fecha de inicio debe ser posterior o igual a la fecha actual. ");
        ////        }

        ////        if (!(DateTime.Compare(FechaFin.Date, FechaInicio.Date) >= 0))
        ////        {
        ////            Flag = false;
        ////            throw new ApplicationException("La fecha fin debe ser mayor  o igual a la fecha de inicio");
        ////        }
        ////    }

        ////    if (!OneActivityIsSelected())
        ////    {
        ////        Flag = false;
        ////        throw new ApplicationException("Debes seleccionar una actividad.");
        ////    }

        ////    return Flag;
        ////}

        //protected void btnGuardar_Click(object sender, EventArgs e)
        //{
        //    int LineasAfectadas = 0;
        //    int IdPlanFisico = 0;
        //    try
        //    {
        //        //if (IsDataValid())
        //        //{
        //            switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //            {
        //                case Acciones.Alta:

        //                    //switch ((TipoFiltroPlanFisico)Enum.Parse(typeof(TipoFiltroPlanFisico), ddlTipoDeFiltro.SelectedValue))
        //                    //{
        //                    //    case TipoFiltroPlanFisico.Riesgo:
        //                    //        MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, "Función no habilitada por el momento", TipoMensaje.MensajeAlerta, ImgNotificacion);

        //                    //        break;
        //                    //    case TipoFiltroPlanFisico.Genero:
        //                    //        LineasAfectadas = AltaPlanFisicoTodo(out IdPlanFisico);
        //                    //        if (IdPlanFisico != 0 && LineasAfectadas != 0)
        //                    //        {
        //                    //            //LineasAfectadas = AltaPlanFisicoDetGenero(Convert.ToInt32(ddlTipoDeRiesgo.SelectedValue), IdPlanFisico);
        //                    //            LimpiarCampos();
        //                    //            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
        //                    //            MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
        //                    //        }
        //                    //        break;
        //                    //    case TipoFiltroPlanFisico.Empleado:
        //                    //        LineasAfectadas = AltaPlanFisicoTodo(out IdPlanFisico);
        //                    //        if (LineasAfectadas != 0)
        //                    //        {
        //                    //            EntEmpleado Colaborador = (EntEmpleado)Session["ListaColaborador"];
        //                    //            LineasAfectadas = AltaPlanFisicoDetEmpleado(Colaborador.IdEmpleado, IdPlanFisico);
        //                    //            if (LineasAfectadas != 0)
        //                    //            {
        //                    //                LimpiarCampos();
        //                    //                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
        //                    //                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
        //                    //            }
        //                    //        }
        //                    //        break;
        //                    //}

        //                    break;
        //                case Acciones.Modificaciones:
        //                    Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
        //                    //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
        //                    break;
        //            }
        //        //}


        //    }
        //    catch (Exception ex)
        //    {
        //        message = UtExcepciones.GetExceptionMessageByType(ex);
        //        //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
        //    }
        //}

        ////public int InsertDeleteActividadesDeportivas(int IdPlanFisico)
        ////{
        ////    int LineasAfectadas = 0;
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

        ////    List<EntActividadesDeportivas> ListActividadesDeportivas = new BusActividadesDeportivas().ListActividadesDeportivasActivas(Convert.ToInt32(Session["IdTipoActividadDeportiva"]), EntMedico.Empleado.Empresa.IdEmpresa);
        ////    List<EntActividadesFisicasPorPlan> ListActividadesFisicasPorInsertar = new List<EntActividadesFisicasPorPlan>();
        ////    List<EntActividadesFisicasPorPlan> ListActividadesFisicasPorEliminar = new List<EntActividadesFisicasPorPlan>();
        ////    EntPlanFisico PlanFisico;

        ////    foreach (var item in ListActividadesDeportivas)
        ////    {

        ////        EntActividadesFisicasPorPlan ActividadesPorPlan = new EntActividadesFisicasPorPlan();
        ////        CheckBox CheckBoxItem = new CheckBox();
        ////        HiddenField CheckSelectedValue = new HiddenField();

        ////        CheckBoxItem = (CheckBox)phActividadesDeportivas.FindControl("CheckBox" + item.IdActividadDeportiva);
        ////        CheckSelectedValue = (HiddenField)phActividadesDeportivas.FindControl("hidCheckBoxValue" + item.IdActividadDeportiva);

        ////        if (CheckBoxItem.Checked)
        ////        {
        ////            ActividadesPorPlan.IdPlanFisico = IdPlanFisico;
        ////            ActividadesPorPlan.IdActividadFisicaPorPlan = Convert.ToInt32(CheckSelectedValue.Value);
        ////            ListActividadesFisicasPorInsertar.Add(ActividadesPorPlan);
        ////        }
        ////    }

        ////    //Para Insertar y eliminar las actividades seleccionadas 
        ////    LineasAfectadas = DeleteActividadesDeportivasPorPlan(IdPlanFisico);


        ////    //switch ((TipoFiltroPlanFisico)Enum.Parse(typeof(TipoFiltroPlanFisico), ddlTipoDeFiltro.SelectedValue))
        ////    //{
        ////    //    case TipoFiltroPlanFisico.Riesgo:
        ////    //        break;
        ////    //    case TipoFiltroPlanFisico.Genero:
        ////    //        if (ddlTipoDeFiltro.SelectedValue != "0")
        ////    //        {
        ////    //            DeletePlanFisicoDet(IdPlanFisico);
        ////    //            InsertPlanFisicoDet(Convert.ToInt32(ddlTipoDeRiesgo.SelectedValue), IdPlanFisico);
        ////    //            LineasAfectadas = InsertActividadesDeportivasPorPlan(ListActividadesFisicasPorInsertar);
        ////    //            PlanFisico = LlenarEntPlanFisicoModificacion(IdPlanFisico);
        ////    //            LineasAfectadas = UpdatePlanFisico(PlanFisico);
        ////    //        }
        ////    //        break;
        ////    //    case TipoFiltroPlanFisico.Empleado:
        ////    //        LineasAfectadas = InsertActividadesDeportivasPorPlan(ListActividadesFisicasPorInsertar);
        ////    //        PlanFisico = LlenarEntPlanFisicoModificacion(IdPlanFisico);
        ////    //        LineasAfectadas = UpdatePlanFisico(PlanFisico);
        ////    //        break;
        ////    //}

        ////    return LineasAfectadas;
        ////}

        ////public EntPlanFisico LlenarEntPlanFisicoModificacion(int IdPlanFisico)
        ////{
        ////    EntPlanFisico PlanFisico = new EntPlanFisico();
        ////    PlanFisico.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();

        ////    PlanFisico.IdPlanFisico = Convert.ToInt32(hidIdPlanFisico.Value);
        ////    PlanFisico.DescPlanFisico = txtNombrePlanFisico.Text;
        ////    PlanFisico.FechaInicio = txtFechaInicio.Text;
        ////    PlanFisico.FechaFin = txtFechaFin.Text;
        ////    PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = Convert.ToInt32(ddlTipoDeFiltro.SelectedValue);
        ////    PlanFisico.IdTipoRiesgoGenero = Convert.ToInt32(ddlTipoDeRiesgo.SelectedValue);

        ////    return PlanFisico;
        ////}
        //public int UpdatePlanFisico(EntPlanFisico PlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisico().UpdatePlanFisico(PlanFisico);
        //    return LineasAfectadas;
        //}

        //public int DeletePlanFisicoDet(int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisicoDet().DeletePlanFisicoDet(IdPlanFisico);
        //    return LineasAfectadas;
        //}
        //public int InsertPlanFisicoDet(int TipoGenero, int IdPlanFisico)
        //{
        //    int LineasAfectas = new BusPlanFisicoDet().InsertPlanFisicoDet(TipoGenero, IdPlanFisico);
        //    return LineasAfectas;
        //}


        //public int DeleteActividadesDeportivasPorPlan(int IdPlanFisico)
        //{
        //    int LineasAfectas = new BusActividadesFisicasPorPlan().DeleteActividadesDeportivasPorPlan(IdPlanFisico);
        //    return LineasAfectas;
        //}

        //public int InsertActividadesDeportivasPorPlan(List<EntActividadesFisicasPorPlan> ListActividadesInsertar)
        //{
        //    int LineasAfectas = new BusActividadesFisicasPorPlan().InsertActividadesDeportivasPorPlan(ListActividadesInsertar);
        //    return LineasAfectas;
        //}

        ////public int DeletePlanFisicoEmpleado(int IdPlanFisico)
        ////{

        ////}

        ////public void LimpiarCampos()
        ////{

        ////    txtNombrePlanFisico.Text = "";
        ////    txtFechaInicio.Text = "";
        ////    txtFechaFin.Text = "";
        ////    ddlTipoDeFiltro.SelectedValue = "0";
        ////    txtBuquedaColaborador.Text = "";
        ////    Session["ListaColaborador"] = null;
        ////    associateContainer.Visible = false;
        ////    LimpiarActividadesDeportivas();

        ////}

        ////public void LimpiarActividadesDeportivas()
        ////{
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
        ////    List<EntActividadesDeportivas> ListActividadesDeportivas = new BusActividadesDeportivas().ListActividadesDeportivasActivas(Convert.ToInt32(Session["IdTipoActividadDeportiva"]), EntMedico.Empleado.Empresa.IdEmpresa);

        ////    foreach (var item in ListActividadesDeportivas)
        ////    {
        ////        CheckBox CheckBoxItem = new CheckBox();
        ////        CheckBoxItem = (CheckBox)phActividadesDeportivas.FindControl("CheckBox" + item.IdActividadDeportiva);
        ////        CheckBoxItem.Checked = false;
        ////    }

        ////}
        ////public bool OneActivityIsSelected()
        ////{
        ////    bool flag = false;
        ////    EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
        ////    List<EntActividadesDeportivas> ListActividadesDeportivas = new BusActividadesDeportivas().ListActividadesDeportivasActivas(Convert.ToInt32(Session["IdTipoActividadDeportiva"]), EntMedico.Empleado.Empresa.IdEmpresa);

        ////    foreach (var item in ListActividadesDeportivas)
        ////    {
        ////        CheckBox CheckBoxItem = new CheckBox();
        ////        CheckBoxItem = (CheckBox)phActividadesDeportivas.FindControl("CheckBox" + item.IdActividadDeportiva);

        ////        if (CheckBoxItem.Checked == true)
        ////        {
        ////            flag = true;
        ////            continue;
        ////        }
        ////    }

        ////    return flag;
        ////}

        //public int AltaPlanFisicoTodo(out int IdPlanFisco)
        //{

        //    int LineasAfectadas = 0;

        //    EntPlanFisico PlanFisico = new EntPlanFisico();
        //    List<EntActividadesFisicasPorPlan> ListActividadesDeportivas = new List<EntActividadesFisicasPorPlan>();
        //    List<EntPlanFiscoDet> EntPlanFisicoDet = new List<EntPlanFiscoDet>();

        //    PlanFisico = LlenarEntPlanFisico();
        //    LineasAfectadas = AltaPlanFisico(PlanFisico, out IdPlanFisco);

        //    //ListActividadesDeportivas = LlenarEntActividadesFisicasPorPlan(IdPlanFisco);
        //    LineasAfectadas = AltaActividadesFisicaPorPlan(ListActividadesDeportivas, IdPlanFisco);


        //    return LineasAfectadas;
        //}
        //public List<EntPlanFiscoDet> LlenarEntPlanFiscoDetRiesgo(int IdTipoDeRiesgo)
        //{
        //    List<EntPlanFiscoDet> PlanFisicoDet = new List<EntPlanFiscoDet>();
        //    return PlanFisicoDet;
        //}

        //public int AltaPlanFisicoDetEmpleado(int IdEmpleado, int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisicoDet().AltaPlanFiscoDetColaborador(IdEmpleado, IdPlanFisico);
        //    return LineasAfectadas;
        //}

        //public int AltaPlanFisicoDetGenero(int TipoGenero, int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisicoDet().AltaPlanFisicoDetGenero(TipoGenero, IdPlanFisico);
        //    return LineasAfectadas;
        //}


        //public int AltaPlanFisico(EntPlanFisico PlanFisico, out int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusPlanFisico().AltaPlanFisico(PlanFisico, out IdPlanFisico);
        //    return LineasAfectadas;
        //}

        //public int AltaActividadesFisicaPorPlan(List<EntActividadesFisicasPorPlan> ActividadesFisica, int IdPlanFisico)
        //{
        //    int LineasAfectadas = new BusActividadesFisicasPorPlan().AltaActividadesFisicaPorPlan(ActividadesFisica, IdPlanFisico);
        //    return LineasAfectadas;

        //}

        //public void generarImagen()
        //{
        //    Session["ListaColaborador"] = null;
        //    EntTipoImagen TipoImagen = new EntTipoImagen();


        //    if (Session["UsuarioEmpleado"] != null)
        //    {
        //        EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

        //        int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
        //        string nombre = "";
        //        string apPaterno = "";
        //        string apMaterno = "";
        //        if (Session["ListaColaborador"] == null)
        //        {
        //            if (!string.IsNullOrEmpty(txtBuquedaColaborador.Text))
        //            {
        //                string[] BusColaborador = this.txtBuquedaColaborador.Text.Split('-');

        //                string IdSocio = "";
        //                string NombreSocio = "";

        //                if (BusColaborador.Length > 1)
        //                {
        //                    IdSocio = BusColaborador[0];
        //                    NombreSocio = BusColaborador[1];
        //                }

        //                if (Session["AutoCompleteList"] != null)
        //                {
        //                    List<EntEmpleado> result = (List<EntEmpleado>)Session["AutoCompleteList"];

        //                    foreach (EntEmpleado empleado in result)
        //                    {
        //                        if (IdSocio.Trim().Equals(empleado.NoColaborador.Trim()) &&
        //                                NombreSocio.Trim().Equals(empleado.NombreCompletoEmpleado.Trim()))
        //                        {
        //                            IdEmpresa = empleado.IdEmpresa;
        //                            nombre = empleado.Nombres;
        //                            apPaterno = empleado.ApellidoPaterno;
        //                            apMaterno = empleado.ApellidoMaterno;
        //                            break;
        //                        }
        //                    }

        //                }

        //                EntEmpleado Empleado = new BusEmpleado().BusquedaEmpleado(IdEmpresa, IdSocio, nombre, apPaterno, apMaterno);
        //                Session["ListaColaborador"] = Empleado;
        //                showAssociateInformation(Empleado, TipoImagen);
        //            }
        //            else {
        //                associateContainer.Visible = false;
        //            }

        //        }
        //    }
        //}


        //protected void showAssociateInformation(EntEmpleado Empleado, EntTipoImagen TipoImagen)
        //{
        //    if (Empleado.IdEmpleado > 0)
        //    {
        //        associateContainer.Visible = true;
        //        lblnombreCompleto.Text = Empleado.NombreCompleto;
        //        if (Empleado.Fotografia != null && Empleado.Fotografia.Length > 0)
        //        {
        //            imagenColaborador.ImageUrl = "~/WfImagenes.aspx?Id=" + Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
        //        }
        //        else
        //        {
        //            imagenColaborador.ImageUrl = "~/AppTema/imagenes/menu/img-no-user.jpg";
        //        }
        //    }
        //    else {
        //        associateContainer.Visible = false;
        //    }

        //}

        //protected void btnFindAssociate_Click(object sender, EventArgs e)
        //{
        //    generarImagen();
        //}

        //protected void GvPlanesFisicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    GvPlanesFisicos.PageIndex = e.NewPageIndex;
        //    LlenarGridViewPlanFisico(Convert.ToInt32(Session["IdTipoActividadDeportiva"]));
        //}

        //protected void GvPlanesFisicos_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        //{

        //    HiddenField hfIdPlanFisico = (HiddenField)GvPlanesFisicos.Rows[e.NewSelectedIndex].FindControl("IdPlanFisico");
        //    int IdPlanFisico = Convert.ToInt32(hfIdPlanFisico.Value);
        //    Session["IdPlanFisicoCola"] = IdPlanFisico.ToString();


        //    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
        //    {
        //        case Acciones.Baja:
        //            hidIdPlanFisico.Value = IdPlanFisico.ToString();
        //            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionEliminar);
        //            //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
        //            break;
        //        case Acciones.Consulta:
        //            GenerarConsultaPlanFisico(IdPlanFisico);
        //            MostrarPaneles(false, false, false, true);
        //            break;
        //        case Acciones.Modificaciones:
        //            LlenarPantallaModificacion(IdPlanFisico);
        //            MostrarPaneles(false, true, false, false);
        //            break;
        //        default:
        //            break;
        //    }
        //}

        //public void LlenarPantallaModificacion(int IdPlanFisico)
        //{

        //    //List<EntActividadesDeportivas> ListActividadesPorPlanFisico = new BusActividadesFisicasPorPlan().GetActividadesFisicasPorPlan(IdPlanFisico);
        //    //EntPlanFisico PlanFisico = new BusPlanFisico().GetPlanFisicoPorId(IdPlanFisico);
        //    //List<EntCatTipoRiesgo> ListTipoDeRiesgo = new BusCatTipoRiesgo().GetCatTipoFiltroPlanFisico();
        //    //int IdEmpleado = 0;

        //    //LlenarDdlTipoDeFiltro(ddlTipoDeFiltro);
        //    //ddlTipoDeFiltro.Enabled = false;

        //    //switch ((TipoFiltroPlanFisico)Enum.Parse(typeof(TipoFiltroPlanFisico), PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico.ToString()))
        //    //{
        //    //    case TipoFiltroPlanFisico.Riesgo:
        //    //        LLenarDdlTipoRiesgo(ddlTipoDeRiesgo);
        //    //        OcultaPanelFormulario(true, false);
        //    //        ddlTipoDeRiesgo.SelectedValue = PlanFisico.IdTipoRiesgoGenero.ToString();
        //    //        break;
        //    //    case TipoFiltroPlanFisico.Genero:
        //    //        LlenaDdlGenero(ddlTipoDeRiesgo);
        //    //        OcultaPanelFormulario(true, false);
        //    //        ddlTipoDeRiesgo.SelectedValue = PlanFisico.IdTipoRiesgoGenero.ToString();
        //    //        break;
        //    //    case TipoFiltroPlanFisico.Empleado:
        //    //        OcultaPanelFormulario(false, true);
        //    //        IdEmpleado = GetIdEmpleado(IdPlanFisico);
        //    //        EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(IdEmpleado);
        //    //        Session["ListaColaborador"] = Empleado;
        //    //        txtBuquedaColaborador.Text = Empleado.NombreCompleto;
        //    //        txtBuquedaColaborador.ReadOnly = true;
        //    //        btnFindAssociate.Enabled = false;
        //    //        showAssociateInformation(Empleado, TipoImagen);

        //    //        break;


        //    //}

        //    //hidIdPlanFisico.Value = PlanFisico.IdPlanFisico.ToString();
        //    //ddlTipoDeFiltro.SelectedValue = PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico.ToString();
        //    //txtNombrePlanFisico.Text = PlanFisico.DescPlanFisico;
        //    //txtFechaInicio.Text = PlanFisico.FechaInicio;
        //    //txtFechaFin.Text = PlanFisico.FechaFin;


        //    //foreach (var item in ListActividadesPorPlanFisico)
        //    //{
        //    //    CheckBox CheckBoxItem = new CheckBox();
        //    //    HiddenField CheckSelectedValue = new HiddenField();

        //    //    CheckBoxItem = (CheckBox)phActividadesDeportivas.FindControl("CheckBox" + item.IdActividadDeportiva);
        //    //    CheckSelectedValue = (HiddenField)phActividadesDeportivas.FindControl("hidCheckBoxValue" + item.IdActividadDeportiva);

        //    //    if (Convert.ToInt32(CheckSelectedValue.Value) == item.IdActividadDeportiva)
        //    //    {
        //    //        CheckBoxItem.Checked = true;
        //    //    }

        //    //}
        //}
        //public int GetIdEmpleado(int IdPlanFisico)
        //{
        //    int IdEmpleado = new BusPlanFisicoDet().GetIdEmpleado(IdPlanFisico);
        //    return IdEmpleado;
        //}

        //protected void btnOtraConsulta_Click(object sender, EventArgs e)
        //{

        //    MostrarPaneles(false, false, true, false);
        //    Session["IdPlanFisicoCola"] = null;
        //}
    }
}