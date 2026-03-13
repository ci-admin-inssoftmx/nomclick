using com.inssoftmx.Entity;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using com.inssoftmx.Business;
using com.inssoftmx.Utils;
using System;
using System.Text.RegularExpressions;

namespace ADHAdmin
{
    public class LlenaControles : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static string sessionRol;
        public EntEmpleado DataEmpleado = new EntEmpleado();
        public EntTipoMensaje TipoMensaje = new EntTipoMensaje();
        public EntTipoImagen TipoImagen = new EntTipoImagen();
        public string Accion;
        public int IdEmpresa;
        public int IdRol;
        public EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
        public EntAlertas Alertas = new EntAlertas();
        public EntMensajes Mensaje = new EntMensajes();
        public UtilsDictionary DiccionarioMensajes = new UtilsDictionary();

        public EntEmpleado InfoSocio = new EntEmpleado();
        public void ValidacionesIniciales()
        {
            bool inicioSesionNom035 = false;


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
                    inicioSesionNom035 = (bool)Session["iniciaSesionNom035"];
                    sessionRol = (string)Session["tipoAccesoSesion"];

                    Accion = (inicioSesionNom035) ? "3" : string.IsNullOrEmpty(Request.QueryString["accion"]) ? "-1" : Request.QueryString["accion"];

                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                    IdRol = AccesoUsuario.Rol.IdRol;
                    Session["Accion"] = Accion;
                    Session["AccionColor"] = Accion;

                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                    throw new ApplicationException(ex.Message);
                }
            }


        }

        public void ObtenerTituloModulo()
        {
            try
            {
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    int idRol = AccesoUsuario.Rol.IdRol;

                    EntModulos Modulo = (EntModulos)Session["Modulo"];

                    if (Modulo != null)
                    {
                        string NombreModulo = Modulo.DescModulo;
                        if (IdRol == 1)
                        {
                            if ("TRABAJADOR".Equals(Modulo.DescModulo))
                            {
                                NombreModulo = "ADMINISTRADOR";
                            }
                        }
                        Label lblNombreModulo = (Label)Master.FindControl("lblTituloModulo");
                        lblNombreModulo.Text = "MÓDULO " + NombreModulo;
                        Image ImgModulo = (Image)Master.FindControl("ImgModulo");
                        ImgModulo.ImageUrl = "~/AppTema/imagenes/menu/" + ObtenerImagenesTituloModulo(NombreModulo);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void TituloModulo(string modulo)
        {
            try
            {
                EntModulos Modulo = (EntModulos)Session["Modulo"];

                if (Modulo != null)
                {
                    string NombreModulo = Modulo.DescModulo;
                    if (IdRol == 1)
                    {
                        if ("TRABAJADOR".Equals(Modulo.DescModulo))
                        {
                            NombreModulo = "ADMINISTRADOR";
                        }
                    }
                    Label lblNombreModulo = (Label)Master.FindControl("lblTituloModulo");
                    lblNombreModulo.Text = "MÓDULO " + NombreModulo;
                    Label valor = (Label)Master.FindControl("Modulo");
                    bool esIntanciaSindicato = new MasterService().esInstanciaSindicato();
                    if (esIntanciaSindicato && "ENVÍO".Equals(modulo))
                    {
                        valor.Text = "ENVÍO MASIVO";

                    }
                    else if (esIntanciaSindicato && "SEGUIMIENTO".Equals(modulo))
                    {
                        valor.Text = "SEGUIMIENTO MASIVO";
                    }
                    else {
                        valor.Text = modulo;
                    }
                   
                    Image ImgModulo = (Image)Master.FindControl("ImgModulo");
                    ImgModulo.ImageUrl = "~/AppTema/imagenes/menu/" + ObtenerImagenesTituloModulo(NombreModulo);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private string ObtenerImagenesTituloModulo(string NombreModulo)
        {
            try
            {
                switch (NombreModulo)
                {
                    case "EMPRESAS":
                        return "icon_TituloEmpresas.png";
                    case "CATÁLOGOS":
                        return "icon_TituloCatalogos.png";
                    case "ADMINISTRADOR":
                        return "icon_TituloAdministrador.png";
                    case "TRABAJADOR":
                        return "icon_TituloTrabajador.png";
                    case "CONFIGURACIÓN":
                        return "icon_TituloSeguridad.png";
                    case "MÉDICO":
                        return "icon_TituloMedico.png";
                    case "FÍSICO":
                        return "icon_TituloFisico.png";
                    case "BIENESTAR INTEGRAL":
                        return "icon_TituloNutricion.png";
                    case "REPORTES":
                        return "icon_TituloReportes.png";
                    case "NOM-035":
                        return "icon_TituloNom035.png";
                    case "PROCESOS":
                        return "icon_TituloNom035.png";
                    case "CENTRO DE NOTIFICACIONES":
                        return "icon_TituloNotificaciones.png";
                    case "BUZÓN DE QUEJAS Y DENUNCIAS":
                        return "icon_TituloBuzon.png";
                    case "AYUDA":
                        return "icon_TituloAYUDA.png";
                    case "LICENCIAMIENTO":
                        return "icon_TituloLicenciamiento.png";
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


        public void MostrarMensaje(Panel PnlMensaje, Label lblTextoMensaje, Button BtnAceptarMensaje, Button BtnCancelarMensaje, Button BtnConfirmarMensaje,
            string Mensaje, string TipoMensaje, Image ImgAlerta)
        {
            try
            {
                PnlMensaje.Visible = true;
                lblTextoMensaje.Text = Mensaje;
                switch (TipoMensaje)
                {
                    case "alert":
                        BtnCancelarMensaje.Visible = false;
                        BtnConfirmarMensaje.Visible = false;
                        BtnAceptarMensaje.Visible = true;
                        ImgAlerta.ImageUrl = "AppTema/images/icon-ok80.png";
                        break;
                    case "confirm":
                        BtnCancelarMensaje.Visible = true;
                        BtnConfirmarMensaje.Visible = true;
                        BtnAceptarMensaje.Visible = false;
                        ImgAlerta.ImageUrl = "AppTema/images/icon-cargando80.png";
                        break;
                    case "exception":
                        BtnCancelarMensaje.Visible = false;
                        BtnConfirmarMensaje.Visible = false;
                        BtnAceptarMensaje.Visible = true;
                        ImgAlerta.ImageUrl = "AppTema/images/icon-alerta80.png";
                        break;
                    case "CargarSocio":
                        BtnCancelarMensaje.Visible = false;
                        BtnConfirmarMensaje.Visible = false;
                        BtnAceptarMensaje.Visible = true;
                        ImgAlerta.ImageUrl = "AppTema/images/icon-empleado.png";
                        break;
                    case "NotaEvolucion":
                        BtnCancelarMensaje.Visible = true;
                        BtnConfirmarMensaje.Visible = false;
                        BtnAceptarMensaje.Visible = true;
                        ImgAlerta.ImageUrl = "AppTema/images/icon-ok80.png";
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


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

        public enum Idiomas
        {
            Español = 1,
            Ingles = 2,
            Portugues = 3
        }

        public enum TipoFiltroPlanFisico
        {
            Riesgo = 1,
            Genero = 2,
            Empleado = 3
        }

        public void ObtenerImagen(Image Img, string TipoImagen, int Id)
        {
            Img.ImageUrl = "~/WfImagenes.aspx?Id=" + Id + "&TipoImagen=" + TipoImagen;
        }

        public void LlenarDdlEmpresas(DropDownList DdlEmpresa, int IdEmpresa)
        {
            try
            {
                DdlEmpresa.Items.Clear();
                DdlEmpresa.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntEmpresas> LstEmpresasPadre = new BusEmpresas().ObtenerEmpresasPadre(IdEmpresa);
                if (LstEmpresasPadre.Count > 0)
                {
                    DdlEmpresa.DataTextField = "DescEmpresa";
                    DdlEmpresa.DataValueField = "IdEmpresa";
                    DdlEmpresa.DataSource = LstEmpresasPadre;
                    DdlEmpresa.DataBind();
                    DdlEmpresa.SelectedValue = IdEmpresa.ToString();
                    DdlEmpresa.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarDdlSubEmpresas(DropDownList DdlSubEmpresa, Panel PnlSubEmpresa, int IdEmpresa)
        {
            try
            {
                DdlSubEmpresa.Items.Clear();
                DdlSubEmpresa.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntEmpresas> LstEmpresasHijo = new List<EntEmpresas>();
                LstEmpresasHijo = new BusEmpresas().ObtenerEmpresasHijo(IdEmpresa);
                if (LstEmpresasHijo.Count > 0)
                {
                    DdlSubEmpresa.DataTextField = "DescEmpresa";
                    DdlSubEmpresa.DataValueField = "IdEmpresa";
                    DdlSubEmpresa.DataSource = LstEmpresasHijo;
                    DdlSubEmpresa.DataBind();
                    DdlSubEmpresa.SelectedValue = string.Empty;
                }
                else
                {
                    DdlSubEmpresa.SelectedValue = string.Empty;
                    PnlSubEmpresa.Visible = false;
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
                string UrlModulo = ModuloSinAccion[0];

                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    idRol = AccesoUsuario.Rol.IdRol;

                    EntSubModulos SubModulos = new BusAccesos().ObtenerModulosPorUrl(UrlModulo, idRol, Accion);

                    if (SubModulos != null && SubModulos.Modulo != null && SubModulos.Modulo.IdModulo > 0)
                    {
                        GenerarEntidadModulo(SubModulos.Modulo.IdModulo, SubModulos.Modulo.DescModulo);
                        GenerarEntidadSubModulo(SubModulos.IdSubModulo, SubModulos.DescSubModulo, SubModulos.Modulo.DescModulo);
                    }
                    else
                    {
                        Response.Redirect((idRol > 1 ? "WfCentroDeNotificaciones.aspx?accion=3" : "WfMenu.aspx"), false);
                    }
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx?=3" : "WfLogin.aspx?=2"), false);
                }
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

        public void GenerarEntidadSubModulo(int IdSubModulo, string DescSubModulo, string descModuloPadre)
        {
            try
            {
                EntSubModulos SubModulo = new EntSubModulos();
                SubModulo.IdSubModulo = IdSubModulo;
                SubModulo.DescSubModulo = DescSubModulo;
                SubModulo.Modulo = new EntModulos();
                SubModulo.Modulo.DescModulo = descModuloPadre;
                Session["SubModulo"] = SubModulo;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarDdlResultado(DropDownList DdlResultados)
        {
            try
            {
                DdlResultados.Items.Clear();
                //DdlResultados.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntCatResultadosCompatibilidadHistoriaClinica> LstResultado = new BusConclucionesHistoriaClinica().ListaResultado();
                if (LstResultado.Count > 0)
                {
                    DdlResultados.DataTextField = "DescResultadosCompatibilidadHistoriaClinica";
                    DdlResultados.DataValueField = "IdCatResultadosCompatibilidadHistoriaClinica";
                    DdlResultados.DataSource = LstResultado;
                    DdlResultados.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarDdlGradoSalud(DropDownList DdlGradoSalud)
        {
            try
            {
                DdlGradoSalud.Items.Clear();
                //DdlGradoSalud.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntCatGradoSalud> LstResultado = new BusConclucionesHistoriaClinica().ListaGradoSalud();
                if (LstResultado.Count > 0)
                {
                    DdlGradoSalud.DataTextField = "DescCatGradoSalud";
                    DdlGradoSalud.DataValueField = "IdCatGradoSalud";
                    DdlGradoSalud.DataSource = LstResultado;
                    DdlGradoSalud.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarDdlCompatibilidad(DropDownList DdlCompatibilidad)
        {
            try
            {
                DdlCompatibilidad.Items.Clear();
                // DdlCompatibilidad.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntCaracteristicasCompatibilidadHistoriaClinica> LstResultado = new BusConclucionesHistoriaClinica().ListaCaracteristicas();
                if (LstResultado.Count > 0)
                {
                    DdlCompatibilidad.DataTextField = "DescCatCaracteristicasCompatibilidadHistoriaClinica";
                    DdlCompatibilidad.DataValueField = "IdCatCaracteristicasCompatibilidadHistoriaClinica";
                    DdlCompatibilidad.DataSource = LstResultado;
                    DdlCompatibilidad.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarDdlPordiagnostico(DropDownList DdlPordiagnostico)
        {
            try
            {
                DdlPordiagnostico.Items.Clear();
                //DdlPordiagnostico.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntCatGradoSaludPordiagnostico> LstResultado = new BusConclucionesHistoriaClinica().ListaGradoSaludDiag();
                if (LstResultado.Count > 0)
                {
                    DdlPordiagnostico.DataTextField = "DescCatGradoSaludPorDiagnostico";
                    DdlPordiagnostico.DataValueField = "IdCatGradoSaludPorDiagnostico";
                    DdlPordiagnostico.DataSource = LstResultado;
                    DdlPordiagnostico.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarDdlTabFrecuencia(DropDownList DdlTabFrecuencia)
        {
            try
            {
                DdlTabFrecuencia.Items.Clear();
                //DdlTabFrecuencia.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntCatTabaquismoFrecuencia> lstTabaquismo = new BusAntecedentesPersonalesNoPatologicos().lstCatTabaquismo();
                if (lstTabaquismo.Count > 0)
                {
                    DdlTabFrecuencia.DataTextField = "DescCatTabaquismoFrecuencia";
                    DdlTabFrecuencia.DataValueField = "IdCatTabaquismoFrecuencia";
                    DdlTabFrecuencia.DataSource = lstTabaquismo;
                    DdlTabFrecuencia.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarDdlTabaquismo(DropDownList DdlTabAnos)
        {
            DdlTabAnos.Items.Clear();
            //DdlTabAnos.Items.Insert(0, new ListItem("Años", string.Empty));
            List<EntCatTabaquismoAnosHabito> lstTabaquismo = new BusAntecedentesPersonalesNoPatologicos().lstCatTabaquismoAnos();
            if (lstTabaquismo.Count > 0)
            {
                DdlTabAnos.DataTextField = "DescCatTabaquismoAnosHabito";
                DdlTabAnos.DataValueField = "IdCatTabaquismoAnosHabito";
                DdlTabAnos.DataSource = lstTabaquismo;
                DdlTabAnos.DataBind();
            }

        }
        public void LlenarDdlExfumador(DropDownList DdlExfumador)
        {
            try
            {
                DdlExfumador.Items.Clear();
                //DdlExfumador.Items.Insert(0, new ListItem("¿Hace Cuanto?", string.Empty));
                List<EntCatTabaquismoExfumador> lstTabaquismo = new BusAntecedentesPersonalesNoPatologicos().lstCatTabaquismoEx();
                if (lstTabaquismo.Count > 0)
                {
                    DdlExfumador.DataTextField = "DescCatTabaquismoExfumador";
                    DdlExfumador.DataValueField = "IdCatTabaquismoExfumador";
                    DdlExfumador.DataSource = lstTabaquismo;
                    DdlExfumador.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarRdlTipoDeHitoria(RadioButtonList rdlTipoDeHitoria)
        {
            try
            {
                rdlTipoDeHitoria.Items.Clear();
                rdlTipoDeHitoria.Items.Insert(0, new ListItem("Seleccione", string.Empty));
                List<EntHistoriaClinicaTipos> LstResultado = new BusHitoriaClinica().listaTipos();
                if (LstResultado.Count > 0)
                {
                    rdlTipoDeHitoria.DataTextField = "DescTipoHistoriaClinica";
                    rdlTipoDeHitoria.DataValueField = "IdTipoHistoriaClinica";
                    rdlTipoDeHitoria.DataSource = LstResultado;
                    rdlTipoDeHitoria.DataBind();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ImagenesAccionesGrid(GridView Grid, string Accion)
        {
            try
            {
                int Columnas = Grid.Columns.Count - 1;
                ButtonField boton = (ButtonField)Grid.Columns[Columnas];
                switch (Accion)
                {
                    case "1":
                        boton.ImageUrl = "~/AppTema/imagenes/icon-consulta.png";
                        break;
                    case "2":
                        boton.ImageUrl = "~/AppTema/imagenes/icon-borrar.png";
                        break;
                    case "3":
                        boton.ImageUrl = "~/AppTema/imagenes/icon-consulta.png";
                        break;
                    case "4":
                        boton.ImageUrl = "~/AppTema/imagenes/icon-editar.png";
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}