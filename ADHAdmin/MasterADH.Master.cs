using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class MasterADH : System.Web.UI.MasterPage
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static string sessionRol;
        EntAccesoUsuarios AccesoUsuario;
        bool esInstanciaSindicato = new MasterService().esInstanciaSindicato();
        string Accion;
        public enum Acciones
        {
            Default = -1,
            Alta = 1,
            Baja = 2,
            Consulta = 3,
            Modificaciones = 4,
            Envio = 5,
            Seguimiento = 6,
            Diagnostico = 7,
            Cuestionario = 8,
            Herramienta = 9,
            NOM035 = 10,
            PreguntasFrecuentes = 11

        }

        protected void Page_Load(object sender, EventArgs e)
        {


            if (Session.IsNewSession)
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx?=3" : "WfLogin.aspx?=2"), true);
            }
            else
            {
                try
                {
                    sessionRol = (string)Session["tipoAccesoSesion"];
                    Accion = GetSessionAccionValue();
                    ObtenerSesionesModulo();

                    if (Session["UsuarioEmpleado"] != null)
                    {
                        AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                        EntEmpleado Empleado = new BusEmpleado().ObtenerImagenEmpleado(AccesoUsuario.Empleado.IdEmpleado);
                        ObtenerImagen();

                        if (!IsPostBack)
                        {
                            lblNombreUsuario.Text = AccesoUsuario.Empleado.NombreCompleto;
                            lblRolUsuario.Text = AccesoUsuario.Rol.DescRol;
                        }

                        ValidateCurrentPagePath();

                        EntModulos Modulo = (EntModulos)Session["Modulo"];
                        if (Modulo != null)
                        {
                            /*
                            * Se adiciona bloque de codigo para cambiar los nombre de los mudulos en caso de ser
                            * un usuario con el rol Master.
                            */
                            if (AccesoUsuario.Rol.IdRol == 1)
                            {
                                if ("TRABAJADOR".Equals(Modulo.DescModulo))
                                {
                                    Modulo.DescModulo = "ADMINISTRADOR";
                                }
                            }
                            int IdModulo = Modulo.IdModulo;
                            GenerarMenu(IdModulo);
                            lblModulo.Text = Modulo.DescModulo;       
                           
                        }

                        EntSubModulos SubModulo = (EntSubModulos)Session["SubModulo"];

                        if (SubModulo != null)
                        {
                            /*
                            * Se adiciona bloque de codigo para cambiar los nombre de los mudulos en caso de ser
                            * un usuario con el rol Master.
                            */
                            if (AccesoUsuario.Rol.IdRol == 1)
                            {
                                if ("TRABAJADOR".Equals(SubModulo.Modulo.DescModulo))
                                {
                                    SubModulo.Modulo.DescModulo = "ADMINISTRADOR";
                                }

                                if ("CARGA INDIVIDUAL".Equals(SubModulo.DescSubModulo))
                                {
                                    SubModulo.DescSubModulo = "ADMINISTRADOR DE LA PLATAFORMA";
                                }
                                else if ("USUARIOS".Equals(SubModulo.DescSubModulo))
                                {
                                    SubModulo.DescSubModulo = "USUARIOS Y CONTRASEÑAS";
                                }
                            }
                            int IdSubModulo = SubModulo.IdSubModulo;
                            GenerarMenuAcciones(IdSubModulo);
                            if (esInstanciaSindicato && "IDENTIFICACIÓN".Equals(SubModulo.DescSubModulo))
                            {
                                lblSubModulo.Text = "IDENTIFICACIÓN MASIVA";
                            }
                            else {
                                lblSubModulo.Text = SubModulo.DescSubModulo;
                            }
                           
                            lblSubModuloPadre.Text = "> " + SubModulo.Modulo.DescModulo;
                        }
                        generaMenuCentrosDeTrabajo(AccesoUsuario);


                    }

                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                    throw new ApplicationException(ex.Message);
                }

            }

        }

        /// <summary>
        /// Método para generar el menu lateral de los centros de trabjo asignados al patrón.
        /// </summary>
        /// <param name="sesionUsuario"></param>
        private void generaMenuCentrosDeTrabajo(EntAccesoUsuarios sesionUsuario)
        {
            if (sesionUsuario.Rol.IdRol == 2)
            {
                LiteralControl LtHtml = new LiteralControl();
                List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new ServiceUsuarios().obtenerCentrosDeTrabajoAsignados(2);
                EntCentroDeTrabajo centroEnSeison = new MasterService().obtenerSesionCentroDeTrabajo(sesionUsuario.Empleado.IdEmpleado);

                LtHtml.Text += " <div class='position-relative'>"
                + "<a style='bottom:-5px; right:-65px' class='position-absolute dropdown'  data-toggle='dropdown' >"
                + "<svg width='19' height='18' version='1.1' id='Capa_1' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' x='0px' y='0px'viewBox='0 0 24 23' style='enable-background:new 0 0 24 23;' xml:space='preserve'><style type='text/css'>.st0{fill:#FA5724;}</style><path class='st0' d='M23,8H13V2c0-0.6-0.4-1-1-1h-1c0-0.6-0.4-1-1-1H3C2.4,0,2,0.4,2,1H1C0.4,1,0,1.4,0,2v21h11h13V9 C24,8.4,23.6,8,23,8z M10.5,21h-8v-1h8V21z M10.5,17h-8v-1h8V17z M10.5,13h-8v-1h8V13z M10.5,9h-8V8h8V9z M10.5,5h-8V4h8V5z M22,21 h-9v-1h9V21z M22,17.9h-9v-1h9V17.9z M22,14.8h-9v-1h9V14.8z M22,11.6h-9v-1h9V11.6z'/></svg>"
                + "</a> ";


                LtHtml.Text += "<ul class='list-group dropdown-menu'>";
                foreach (EntCentroDeTrabajo centro in listaCentrosDeTrabajo)
                {
                    bool esInstanciaSindicato = new MasterService().esInstanciaSindicato();
                    string idRadio = "radioCentroMenu_" + centro.idCentroDeTrabajo;
                    string check = "";

                    if (centro.idCentroDeTrabajo == centroEnSeison.idCentroDeTrabajo)
                    {
                        check = "checked";
                    }
                    LtHtml.Text += "<li class='list-unstyled'>"
                           + "<div class='custom-controles custom-radio'>"
                           + "<input type='radio' class='custom-controles-input' id='" + idRadio + "' name='radioSesionPatronMenu' value='" + centro.idCentroDeTrabajo + "' " + check +
                           " onclick='fn_recargarAplicacion(\"" + check + "\",this.value, \"" + centro.nombre + "\" ) '/>"
                           + "<label class='custom-controles-label' for='" + idRadio + "'>"
                           + "" + (esInstanciaSindicato ? centro.jerarquiaCT : centro.nombre) + "</label>"
                           + "</div>"
                           + "</li>";
                }
                LtHtml.Text += "</ul>";
                LtHtml.Text += "</div>";
                CentrosDeTrabajoMenu.Controls.Add(LtHtml);
            }
        }


        private void ValidateCurrentPagePath()
        {
            try
            {
                string CurrentPagePath = HttpContext.Current.Request.Url.AbsolutePath;
                if (Session["ModuleAccion"] == null)
                {
                    SetModuleAccionPathSession(CurrentPagePath);
                }

                string LastPagePath = GetModuleAccionPathSession();
                if (isChangePage(LastPagePath, CurrentPagePath))
                {
                    SetSessionAccionValue("1");
                    SetModuleAccionPathSession(CurrentPagePath);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void SetSessionAccionValue(String value)
        {
            Session["Accion"] = value;
        }
        private string GetSessionAccionValue()
        {
            string accion = "-1";

            if (Session["Accion"] != null)
            {
                accion = Session["Accion"].ToString();
            }

            return accion;
        }
        private string GetModuleAccionPathSession()
        {
            string moduleAccion = string.Empty;

            if (Session["ModuleAccion"] != null)
            {
                moduleAccion = Session["ModuleAccion"].ToString();
            }

            return moduleAccion;
        }
        private void SetModuleAccionPathSession(string currentPagePath)
        {
            Session["ModuleAccion"] = currentPagePath;
        }
        private bool isChangePage(string lastPagePath, string currentPagePath)
        {
            return !lastPagePath.Trim().Equals(currentPagePath.Trim());
        }

        protected void LnkCerrarSesion_Click(object sender, EventArgs e)
        {

            // string tipoAcceso = (string)Session["tipoAccesoSesion"];
            Session.Clear();
            Session.Abandon();
            Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx" : "WfLogin.aspx"), true);
            //Response.Cookies["UserType"].Value = null;

            //Response.Expires = -1500;
            //Response.Cache.SetNoServerCaching();
            //Response.Cache.SetAllowResponseInBrowserHistory(false);
            //Response.CacheControl = "no-cache";
            //Response.Cache.SetNoStore();

            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
            //    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            //}

            //if (Request.Cookies["AuthToken"] != null)
            //{
            //    Response.Cookies["AuthToken"].Value = string.Empty;
            //    Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
            //}

        }


        protected void ImgBtnMenu_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("WfMenu.aspx", false);
        }

        protected void BtnAlta_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Alta));
        }

        protected void BtnBaja_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Baja));
        }

        protected void BtnConsulta_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Consulta));
        }

        protected void BtnModificacion_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Modificaciones));
        }
        protected void BtnEnvio_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Envio));
        }
        protected void BtnSeguimiento_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Seguimiento));
        }
        protected void BtnDiagnostico_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Diagnostico));
        }
        protected void BtnCuestionario_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Cuestionario));
        }
        protected void BtnHerramienta_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.Herramienta));
        }
        protected void BtnNOM035_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.NOM035));
        }
        protected void BtnPreguntasFrecuentes_Click(object sender, EventArgs e)
        {
            RedireccionSubModulo(Convert.ToInt32(Acciones.PreguntasFrecuentes));
        }
        public string RemoveAccentsWithRegEx(string inputString)
        {
            try
            {
                Regex replace_a_Accents = new Regex("[á|Á]", RegexOptions.Compiled);
                Regex replace_e_Accents = new Regex("[é|É]", RegexOptions.Compiled);
                Regex replace_i_Accents = new Regex("[í|Í]", RegexOptions.Compiled);
                Regex replace_o_Accents = new Regex("[ó|Ó]", RegexOptions.Compiled);
                Regex replace_u_Accents = new Regex("[ú|Ú]", RegexOptions.Compiled);
                inputString = replace_a_Accents.Replace(inputString, "A");
                inputString = replace_e_Accents.Replace(inputString, "E");
                inputString = replace_i_Accents.Replace(inputString, "I");
                inputString = replace_o_Accents.Replace(inputString, "O");
                inputString = replace_u_Accents.Replace(inputString, "U");
                return inputString;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarMenu(int IdModuloSeleccionado)
        {
            try
            {
                int IdRol = AccesoUsuario.Rol.IdRol;
                List<EntAccesoModulosRol> lstAccesoModulosRol = new BusAccesos().ObtenerModulosMenu(IdRol);
                foreach (EntAccesoModulosRol accesoModulosRol in lstAccesoModulosRol)
                {
                    int IdModulo = accesoModulosRol.Modulo.IdModulo;
                    string DescModulo = accesoModulosRol.Modulo.DescModulo;

                    /*
                    * Se adiciona bloque de codigo para cambiar los nombre de los mudulos en caso de ser
                    * un usuario con el rol Master.
                    */
                    if (IdRol == 1)
                    {
                        if ("TRABAJADOR".Equals(accesoModulosRol.Modulo.DescModulo))
                        {
                            accesoModulosRol.Modulo.DescModulo = "ADMINISTRADOR";
                        }
                    }
                    LiteralControl LtHtml = new LiteralControl();
                    LtHtml.Text += "<li " + (IdModulo == IdModuloSeleccionado ? "class='nav-item active'" : "class='nav-item'") + ">"; //Clase que muestra el módulo seleccionado
                    LtHtml.Text += "<a class='nav-link'>";
                    LtHtml.Text += "<i class='" + ObtenerIconoPorModulo(DescModulo) + "'></i>"; //Icono del menú lateral
                    LtHtml.Text += "<span class='nav-label'>" + accesoModulosRol.Modulo.DescModulo + "</span>";
                    LtHtml.Text += "<span class='fa arrow'></span>"; //Muestra la flecha del menu lateral
                    LtHtml.Text += "</a>";
                    PhModulos.Controls.Add(LtHtml);

                    GenerarSubMenu(IdModulo, IdRol, PhModulos);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</li>";
                    PhModulos.Controls.Add(LtHtml);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarSubMenu(int IdModulo, int IdRol, PlaceHolder PhModulos)
        {
            try
            {
                int IdSubModulo = 0;
                string Response = string.Empty;
                if (Session["SubModulo"] != null)
                {
                    EntSubModulos SubModulos = (EntSubModulos)Session["SubModulo"];
                    IdSubModulo = SubModulos.IdSubModulo;
                    int Accion = ObtenerAccionesSubModulo(IdSubModulo);
                    if (Accion > 1)
                    {
                        SetSessionAccionValue(Accion.ToString());
                    }
                }

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<ul class='nav nav-second-level collapse'>";
                PhModulos.Controls.Add(LtHtml);

                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new BusAccesos().ObtenerSubModulos(IdModulo, IdRol);
                foreach (EntAccesoSubModulosRol AccesoSubModulosRol in LstAccesoSubModulosRol)
                {
                    LtHtml = new LiteralControl();

                    /*
                    * Se adiciona bloque de codigo para cambiar los nombre de los mudulos en caso de ser
                    * un usuario con el rol Master.
                    */
                    if (IdRol == 1)
                    {
                        if ("CARGA INDIVIDUAL".Equals(AccesoSubModulosRol.SubModulo.DescSubModulo))
                        {
                            AccesoSubModulosRol.SubModulo.DescSubModulo = "ADMINISTRADOR DE LA PLATAFORMA";
                        }
                        else if ("USUARIOS".Equals(AccesoSubModulosRol.SubModulo.DescSubModulo))
                        {
                            AccesoSubModulosRol.SubModulo.DescSubModulo = "USUARIOS Y CONTRASEÑAS";
                        }
                    }

                    if (esUnValorNumerico(AccesoSubModulosRol.SubModulo.URL))
                    {
                        int IdModuloSeleccionado = Session["ModuloSubModulos"] != null ? (int)Session["ModuloSubModulos"] : 0;
                        int IdModuloSubModulo = Convert.ToInt16(AccesoSubModulosRol.SubModulo.URL);

                        LtHtml.Text += "<li  id='menuProcesosList' " + (IdModuloSubModulo == IdModuloSeleccionado ? "class='active'" : string.Empty) + ">"; //Clase que muestra el módulo seleccionado
                        if (AccesoSubModulosRol.SubModulo.DescSubModulo.Equals("PROCESOS"))
                        {
                            LtHtml.Text += "<a>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }
                        else {
                            LtHtml.Text += "<a>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }



                        PhModulos.Controls.Add(LtHtml);
                        LtHtml = new LiteralControl();

                        GenerarSubMenuInterno(IdModuloSubModulo, IdRol, PhModulos);
                    }
                    else
                    {
                        LtHtml.Text += "<li " + (AccesoSubModulosRol.SubModulo.IdSubModulo == IdSubModulo ? "class='active1'" : string.Empty) + ">";

                        if (AccesoSubModulosRol.SubModulo.DescSubModulo == "EMPRESA" || AccesoSubModulosRol.SubModulo.DescSubModulo == "REPORTES"
                            || AccesoSubModulosRol.SubModulo.DescSubModulo == "NOTIFICACIONES" || AccesoSubModulosRol.SubModulo.DescSubModulo == "POLÍTICAS"
                            || AccesoSubModulosRol.SubModulo.DescSubModulo == "BUZÓN" || AccesoSubModulosRol.SubModulo.DescSubModulo == "LICENCIAMIENTO"
                            || AccesoSubModulosRol.SubModulo.DescSubModulo == "PANEL GENERAL" || AccesoSubModulosRol.SubModulo.DescSubModulo == "CARPETA DIGITAL")
                        {

                            if (AccesoSubModulosRol.SubModulo.DescSubModulo == "POLÍTICAS" && IdRol <= 2)
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=1'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }
                            else if (AccesoSubModulosRol.SubModulo.DescSubModulo == "BUZÓN" && IdRol == 3)
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=1'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }
                            else
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=3'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }

                        }
                        else if (AccesoSubModulosRol.SubModulo.DescSubModulo == "ASISTENCIA")
                        {
                            LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=9'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }
                        else
                        {
                            LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=1'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }
                    }

                    LtHtml.Text += "</li>";
                    PhModulos.Controls.Add(LtHtml);
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</ul>";
                PhModulos.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void GenerarSubMenuInterno(int IdModulo, int IdRol, PlaceHolder PhModulos)
        {
            try
            {
                int IdSubModulo = 0;
                string Response = string.Empty;
                if (Session["SubModulo"] != null)
                {
                    EntSubModulos SubModulos = (EntSubModulos)Session["SubModulo"];
                    IdSubModulo = SubModulos.IdSubModulo;
                    int Accion = ObtenerAccionesSubModulo(IdSubModulo);
                    if (Accion > 1)
                    {
                        SetSessionAccionValue(Accion.ToString());
                    }
                }

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<ul class='nav nav-second-level collapse'>";
                PhModulos.Controls.Add(LtHtml);
                

                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new BusAccesos().ObtenerSubModulos(IdModulo, IdRol);
                foreach (EntAccesoSubModulosRol AccesoSubModulosRol in LstAccesoSubModulosRol)
                {
                    if (!esUnValorNumerico(AccesoSubModulosRol.SubModulo.URL))
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + (AccesoSubModulosRol.SubModulo.IdSubModulo == IdSubModulo ? "class='active1'" : string.Empty) + ">";
                        if (AccesoSubModulosRol.SubModulo.DescSubModulo == "PREVENCIÓN/PROMOVER")
                        {
                            if ("Colaborador" == (string)Session["tipoAccesoSesion"])
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=3'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }
                            else
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=1'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }
                        }
                        else if (AccesoSubModulosRol.SubModulo.DescSubModulo == "IDENTIFICACIÓN")
                        {
                            if (IdRol == 2 && esInstanciaSindicato) { 
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=5'>IDENTIFICACIÓN MASIVA</a>";
                            }
                            else  if ("Colaborador" == (string)Session["tipoAccesoSesion"])
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=8'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }
                            else
                            {
                                LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=5'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                            }

                        }

                        else if (AccesoSubModulosRol.SubModulo.DescSubModulo == "ANÁLISIS")
                        {
                            LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=7'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }
                        else
                        {
                            lblSubModuloPadre.Text = "" + AccesoSubModulosRol.SubModulo.Modulo.DescModulo;
                            LtHtml.Text += "<a href='" + AccesoSubModulosRol.SubModulo.URL + "?accion=1'>" + AccesoSubModulosRol.SubModulo.DescSubModulo + "</a>";
                        }

                        LtHtml.Text += "</li>";

                        PhModulos.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</ul>";

                PhModulos.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private bool esUnValorNumerico(String url)
        {
            Regex regex = new Regex("^[0-9]+$");

            return regex.IsMatch(url);
        }

        public void GenerarMenuAcciones(int IdSubModulo)
        {
            try
            {
                int IdRol = AccesoUsuario.Rol.IdRol;
                string status = string.Empty;

                if (Session["AccionColor"] != null)
                {
                    status = Session["AccionColor"].ToString();
                }

                List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new BusAccesos().ObtenerOperaciones(IdSubModulo, IdRol);
                foreach (EntAccesoOperacionesRol entAccesoOperacionesRol in LstAccesoOperacionesRol)
                {
                    #region menú superior alta
                    if (entAccesoOperacionesRol.Alta)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("1" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnAlta = new Button();
                        BtnAlta.ID = "BtnAlta";
                        BtnAlta.Text = "ALTA";
                        BtnAlta.CausesValidation = false;
                        BtnAlta.Click += BtnAlta_Click;
                        PhAcciones.Controls.Add(BtnAlta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion

                    #region menú superior baja
                    if (entAccesoOperacionesRol.Baja)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("2" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnBaja = new Button();
                        BtnBaja.ID = "BtnBaja";
                        BtnBaja.Text = "BAJA";
                        BtnBaja.CausesValidation = false;
                        BtnBaja.Click += BtnBaja_Click;
                        PhAcciones.Controls.Add(BtnBaja);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion

                    #region menú superior consulta
                    if (entAccesoOperacionesRol.Consulta)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("3" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnConsulta = new Button();
                        BtnConsulta.ID = "BtnConsulta";
                        BtnConsulta.Text = "CONSULTA";
                        BtnConsulta.CausesValidation = false;
                        BtnConsulta.Click += BtnConsulta_Click;
                        PhAcciones.Controls.Add(BtnConsulta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion

                    #region menú superior modificación
                    if (entAccesoOperacionesRol.Modificacion)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("4" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnModificacion = new Button();
                        BtnModificacion.ID = "BtnModificacion";
                        BtnModificacion.Text = "MODIFICACIÓN";
                        BtnModificacion.CausesValidation = false;
                        BtnModificacion.Click += BtnModificacion_Click;
                        PhAcciones.Controls.Add(BtnModificacion);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior envio
                    if (entAccesoOperacionesRol.Envio)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("5" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnEnvio = new Button();
                        BtnEnvio.ID = "BtnEnvio";
                        BtnEnvio.Text = aplicaSindicato(IdRol) ?  "ENVÍO MASIVO" : "ENVÍO";
                        BtnEnvio.CausesValidation = false;
                        BtnEnvio.Click += BtnEnvio_Click;
                        PhAcciones.Controls.Add(BtnEnvio);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior Seguimiento
                    if (entAccesoOperacionesRol.Seguimiento)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("6" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnSeguimiento = new Button();
                        BtnSeguimiento.ID = "BtnSeguimiento";
                        BtnSeguimiento.Text = aplicaSindicato(IdRol) ? "SEGUIMIENTO MASIVO"  :"SEGUIMIENTO";
                        BtnSeguimiento.CausesValidation = false;
                        BtnSeguimiento.Click += BtnSeguimiento_Click;
                        PhAcciones.Controls.Add(BtnSeguimiento);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior Diagnostico
                    if (entAccesoOperacionesRol.Diagnostico)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("7" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnDiagnostico = new Button();
                        BtnDiagnostico.ID = "BtnDiagnostico";
                        BtnDiagnostico.Text = "DIAGNÓSTICO";
                        BtnDiagnostico.CausesValidation = false;
                        BtnDiagnostico.Click += BtnDiagnostico_Click;
                        PhAcciones.Controls.Add(BtnDiagnostico);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior Cuestionario
                    if (entAccesoOperacionesRol.Cuestionario)
                    {
                        //if (!aplicaSindicato(IdRol)) {
                            LiteralControl LtHtml = new LiteralControl();
                            LtHtml.Text += "<li " + ("8" == status ? "class='active-menu'" : string.Empty) + ">";
                            LtHtml.Text += "<a>";
                            PhAcciones.Controls.Add(LtHtml);

                            Button BtnCuestionario = new Button();
                            BtnCuestionario.ID = "BtnCuestionario";
                            BtnCuestionario.Text = "CUESTIONARIO";
                            BtnCuestionario.CausesValidation = false;
                            BtnCuestionario.Click += BtnCuestionario_Click;
                            PhAcciones.Controls.Add(BtnCuestionario);

                            LtHtml = new LiteralControl();
                            LtHtml.Text += "</a>";
                            LtHtml.Text += "</li>";
                            PhAcciones.Controls.Add(LtHtml);
                        //}
                    }
                    #endregion
                    #region menú superior Herramienta
                    if (entAccesoOperacionesRol.Herramienta)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("9" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnHerramienta = new Button();
                        BtnHerramienta.ID = "BtnHerramienta";
                        BtnHerramienta.Text = "HERRAMIENTA";
                        BtnHerramienta.CausesValidation = false;
                        BtnHerramienta.Click += BtnHerramienta_Click;
                        PhAcciones.Controls.Add(BtnHerramienta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior NOM035
                    if (entAccesoOperacionesRol.NOM035)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("10" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnNOM035 = new Button();
                        BtnNOM035.ID = "BtnNOM035";
                        BtnNOM035.Text = "NOM-035";
                        BtnNOM035.CausesValidation = false;
                        BtnNOM035.Click += BtnNOM035_Click;
                        PhAcciones.Controls.Add(BtnNOM035);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                    #region menú superior PreguntasFrecuentes
                    if (entAccesoOperacionesRol.PreguntasFrecuentes)
                    {
                        LiteralControl LtHtml = new LiteralControl();
                        LtHtml.Text += "<li " + ("11" == status ? "class='active-menu'" : string.Empty) + ">";
                        LtHtml.Text += "<a>";
                        PhAcciones.Controls.Add(LtHtml);

                        Button BtnPreguntasFrecuentes = new Button();
                        BtnPreguntasFrecuentes.ID = "BtnPreguntasFrecuentes";
                        BtnPreguntasFrecuentes.Text = "PREGUNTAS FRECUENTES";
                        BtnPreguntasFrecuentes.CausesValidation = false;
                        BtnPreguntasFrecuentes.Click += BtnPreguntasFrecuentes_Click;
                        PhAcciones.Controls.Add(BtnPreguntasFrecuentes);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</a>";
                        LtHtml.Text += "</li>";
                        PhAcciones.Controls.Add(LtHtml);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerAccionesSubModulo(string NombreSubModulo)
        {
            try
            {
                int IdRol = AccesoUsuario.Rol.IdRol;
                List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new BusAccesos().ObtenerOperaciones(NombreSubModulo, IdRol);
                foreach (EntAccesoOperacionesRol entAccesoOperacionesRol in LstAccesoOperacionesRol)
                {
                    if (entAccesoOperacionesRol.Alta)
                    {
                        return Convert.ToInt32(Acciones.Alta);
                    }

                    if (entAccesoOperacionesRol.Baja)
                    {
                        return Convert.ToInt32(Acciones.Baja);
                    }

                    if (entAccesoOperacionesRol.Consulta)
                    {
                        return Convert.ToInt32(Acciones.Consulta);
                    }

                    if (entAccesoOperacionesRol.Modificacion)
                    {
                        return Convert.ToInt32(Acciones.Modificaciones);
                    }
                    if (entAccesoOperacionesRol.Envio)
                    {
                        return Convert.ToInt32(Acciones.Envio);
                    }
                    if (entAccesoOperacionesRol.Seguimiento)
                    {
                        return Convert.ToInt32(Acciones.Seguimiento);
                    }
                    if (entAccesoOperacionesRol.Diagnostico)
                    {
                        return Convert.ToInt32(Acciones.Diagnostico);
                    }
                    if (entAccesoOperacionesRol.Cuestionario)
                    {
                        return Convert.ToInt32(Acciones.Cuestionario);
                    }
                    if (entAccesoOperacionesRol.Herramienta)
                    {
                        return Convert.ToInt32(Acciones.Herramienta);
                    }
                    if (entAccesoOperacionesRol.NOM035)
                    {
                        return Convert.ToInt32(Acciones.NOM035);
                    }
                    if (entAccesoOperacionesRol.PreguntasFrecuentes)
                    {
                        return Convert.ToInt32(Acciones.PreguntasFrecuentes);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public bool aplicaSindicato(int idRol) {
            return idRol == 2 && esInstanciaSindicato;
        }

        public int ObtenerAccionesSubModulo(int IdSubModulo)
        {
            try
            {
                int IdRol = AccesoUsuario.Rol.IdRol;
                List<EntAccesoOperacionesRol> LstAccesoOperacionesRol = new BusAccesos().ObtenerOperaciones(IdSubModulo, IdRol);
                foreach (EntAccesoOperacionesRol entAccesoOperacionesRol in LstAccesoOperacionesRol)
                {
                    if (entAccesoOperacionesRol.Alta)
                    {
                        return Convert.ToInt32(Acciones.Alta);
                    }

                    if (entAccesoOperacionesRol.Baja)
                    {
                        return Convert.ToInt32(Acciones.Baja);
                    }

                    if (entAccesoOperacionesRol.Consulta)
                    {
                        return Convert.ToInt32(Acciones.Consulta);
                    }

                    if (entAccesoOperacionesRol.Modificacion)
                    {
                        return Convert.ToInt32(Acciones.Modificaciones);
                    }
                    if (entAccesoOperacionesRol.Envio)
                    {
                        return Convert.ToInt32(Acciones.Envio);
                    }
                    if (entAccesoOperacionesRol.Seguimiento)
                    {
                        return Convert.ToInt32(Acciones.Seguimiento);
                    }
                    if (entAccesoOperacionesRol.Diagnostico)
                    {
                        return Convert.ToInt32(Acciones.Diagnostico);
                    }
                    if (entAccesoOperacionesRol.Cuestionario)
                    {
                        return Convert.ToInt32(Acciones.Cuestionario);
                    }
                    if (entAccesoOperacionesRol.Herramienta)
                    {
                        return Convert.ToInt32(Acciones.Herramienta);
                    }
                    if (entAccesoOperacionesRol.NOM035)
                    {
                        return Convert.ToInt32(Acciones.NOM035);
                    }
                    if (entAccesoOperacionesRol.PreguntasFrecuentes)
                    {
                        return Convert.ToInt32(Acciones.PreguntasFrecuentes);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarEntidadModulo(int IdModulo, string DescModulo)
        {
            try
            {
                EntModulos Modulo = new EntModulos();
                Modulo.IdModulo = IdModulo;
                Modulo.DescModulo = DescModulo;
                Session["Modulo"] = Modulo;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarEntidadSubModulo(int IdSubModulo, string DescSubModulo, string SubModuloPadre)
        {
            try
            {
                EntSubModulos SubModulo = new EntSubModulos();
                SubModulo.IdSubModulo = IdSubModulo;
                SubModulo.DescSubModulo = DescSubModulo;
                SubModulo.Modulo = new EntModulos();
                SubModulo.Modulo.DescModulo = SubModuloPadre;
                Session["SubModulo"] = SubModulo;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerImagen()
        {
            try
            {
                EntTipoImagen TipoImagen = new EntTipoImagen();
                Image ImgUsuario = new Image();
                ImgUsuario.ID = "ImgUsuario";
                ImgUsuario.ImageUrl = "~/WfImagenes.aspx?Id=" + AccesoUsuario.Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
                PhImgUsuario.Controls.Add(ImgUsuario);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void RedireccionSubModulo(int Accion)
        {
            try
            {
                if (Session["SubModulo"] != null)
                {
                    EntSubModulos SubModulo = (EntSubModulos)Session["SubModulo"];
                    int IdSubModulo = SubModulo.IdSubModulo;
                    string URL = new BusAccesos().ObtenerUrlSubModulo(IdSubModulo);
                    SetSessionAccionValue(Accion.ToString());
                    Response.Redirect("~/" + URL + "?accion=" + Accion, false);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ObtenerIconoPorModulo(string Modulo)
        {
            try
            {
                switch (Modulo)
                {
                    case "EMPRESAS":
                        return "icon-empresa";
                    case "CATÁLOGOS":
                        return "icon-icon_cat";
                    case "ADMINISTRADOR":
                        return "icon-trabajador";
                    case "TRABAJADOR":
                        return "icon-trabajador";
                    case "CONFIGURACIÓN":
                        return "icon-icon_seg";
                    case "MÉDICO":
                        return "icon-icon_med";
                    case "FÍSICO":
                        return "icon-icon_fisico";
                    case "BIENESTARINTEGRAL":
                        return "icon-icon_nutri";
                    case "REPORTES":
                        return "icon-icon_rep";
                    case "NOM-035":
                        return "icon-nom-035";
                    case "CENTRO DE NOTIFICACIONES":
                        return "icon-notificacion";
                    case "AYUDA":
                        return "icon-ayuda";
                    case "BUZÓN DE QUEJAS Y DENUNCIAS":
                        return "icon-buzon";
                    case "LICENCIAMIENTO":
                        return "icon-licenciamiento";
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerSesionesModulo()
        {
            int idRol = 0;

            try
            {
                string CurrentUrl = HttpContext.Current.Request.Url.AbsoluteUri;
                string[] ArregloUrl = CurrentUrl.Split('/');
                string[] ModuloSinAccion = ArregloUrl[ArregloUrl.Length - 1].Split('?');
                string UrlModulo = Server.HtmlDecode(ModuloSinAccion[0]);

                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    idRol = AccesoUsuario.Rol.IdRol;

                    EntSubModulos SubModulos = new BusAccesos().ObtenerModulosPorUrl(UrlModulo, idRol, Accion);

                    if (SubModulos != null && SubModulos.Modulo != null && SubModulos.Modulo.IdModulo > 0)
                    {
                        EntSubModulos ModuloSubModulos = new BusAccesos().ObtenerModulosPorUrl(Convert.ToString(SubModulos.Modulo.IdModulo), idRol, Accion);

                        if (ModuloSubModulos != null && ModuloSubModulos.IdSubModulo > 0)
                        {
                            GenerarEntidadModulo(ModuloSubModulos.Modulo.IdModulo, ModuloSubModulos.Modulo.DescModulo);

                            Session["ModuloSubModulos"] = SubModulos.Modulo.IdModulo;
                        }
                        else
                        {
                            GenerarEntidadModulo(SubModulos.Modulo.IdModulo, SubModulos.Modulo.DescModulo);
                            GenerarEntidadSubModulo(SubModulos.IdSubModulo, SubModulos.DescSubModulo, SubModulos.Modulo.DescModulo);

                            Session["ModuloSubModulos"] = null;
                        }
                    }
                    else
                    {
                        Session["ModuloSubModulos"] = null;
                        Session.Clear();
                        Session.Abandon();
                        Response.Redirect((idRol > 1 ? "WfCentroDeNotificaciones.aspx?accion=3" : "WfMenu.aspx"), false);
                    }
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx?=3" : "WfLogin.aspx?=2"), true);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void lnkAvisoPrivacidad_Click(object sender, EventArgs e)
        {
            try
            {
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                string AvisoPrivacidad = new BusEmpresas().ObtenerAvisoPrivacidad(IdEmpresa);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
        }
    }
}