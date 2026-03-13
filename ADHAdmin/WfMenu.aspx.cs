using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfMenu : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static string sessionRol;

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
                ValidacionesIniciales();

                try
                {
                    sessionRol = (string)Session["tipoAccesoSesion"];
                    GenerarMenu();
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

                    if (AccesoUsuario != null && AccesoUsuario.Empleado != null)
                    {
                        if (!IsPostBack)
                        {
                            EntTipoImagen TipoImagen = new EntTipoImagen();
                            lblNombreUsuario.Text = AccesoUsuario.Empleado.NombreCompleto;
                            lblRolUsuario.Text = AccesoUsuario.Rol.DescRol;

                            EntEmpleado Empleado = new BusEmpleado().ObtenerImagenEmpleado(AccesoUsuario.Empleado.IdEmpleado);
                        }
                        ObtenerImagen();
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                    throw new ApplicationException(ex.Message);
                }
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
                PhImgUsuarioMenu.Controls.Add(ImgUsuario);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarMenu()
        {
            try
            {
                string Menu = string.Empty;
                string Response = string.Empty;

                if (AccesoUsuario != null && AccesoUsuario.Rol != null)
                {
                    int IdRol = AccesoUsuario.Rol.IdRol;
                    List<EntAccesoModulosRol> lstAccesoModulosRol = new BusAccesos().ObtenerModulosMenu(IdRol);

                    int count = 1;

                    foreach (EntAccesoModulosRol accesoModulosRol in lstAccesoModulosRol)
                    {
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

                        int IdModulo = new BusAccesos().ObtenerIdModuloPorNombre(DescModulo);
                        //GenerarEntidadModulo(IdModulo, DescModulo);
                        List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new BusAccesos().ObtenerSubModulos(DescModulo, IdRol);
                        foreach (EntAccesoSubModulosRol accesoSubModulosRol in LstAccesoSubModulosRol)
                        {
                            string NombreSubModulo = accesoSubModulosRol.SubModulo.DescSubModulo;
                            int IdSubModulo = new BusAccesos().ObtenerIdSubModuloPorNombre(NombreSubModulo);
                            //GenerarEntidadSubModulo(IdSubModulo, NombreSubModulo);
                            int Accion = ObtenerAccionesSubModulo(IdSubModulo);
                            Session["Accion"] = Accion.ToString();
                            Response = accesoSubModulosRol.SubModulo.URL + "?accion=" + Accion;
                            break;
                        }

                        LiteralControl ltMenus = new LiteralControl();
                        ltMenus.Text += " <li>";

                        ltMenus.Text += "<a id='" + RemoveAccentsWithRegEx(DescModulo) + "' href='" + Response + "' >";

                        ltMenus.Text += " <div class='" + GenerarClasesPorModulo(DescModulo) + "'>";
                        ltMenus.Text += " <div class='ch-info' > ";
                        ltMenus.Text += "   <div class='ch-border'>";
                        ltMenus.Text += "<img src='" + GenerarImagenesPorModulo(DescModulo) + "'  >";
                        PhMenu.Controls.Add(ltMenus);

                        ltMenus = new LiteralControl();

                        ltMenus.Text += "  <h3>" + accesoModulosRol.Modulo.DescModulo + "</h3>";
                        ltMenus.Text += " </div> ";
                        ltMenus.Text += " </div> ";
                        ltMenus.Text += " </div> ";

                        ltMenus.Text += "</a>";

                        ltMenus.Text += "  </li>";
                        PhMenu.Controls.Add(ltMenus);
                        count++;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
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
                }
                return 0;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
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

        public string GenerarClasesPorModulo(string Modulo)
        {
            try
            {
                switch (Modulo)
                {
                    case "EMPRESAS":
                        return "ch-item ch-img-1";
                    case "CATÁLOGOS":
                        return "ch-item ch-img-10";
                    case "ADMINISTRADOR":
                        return "ch-item ch-img-12";
                    case "TRABAJADOR":
                        return "ch-item ch-img-12";
                    case "CONFIGURACIÓN":
                        return "ch-item ch-img-9";
                    case "MÉDICO":
                        return "ch-item ch-img-4";
                    case "FÍSICO":
                        return "ch-item ch-img-5";
                    case "BIENESTAR INTEGRAL":
                        return "ch-item ch-img-3";
                    case "REPORTES":
                        return "ch-item ch-img-11";
                    case "NOM-035":
                        return "ch-item ch-img-10";
                    case "CENTRO DE NOTIFICACIONES":
                        return "ch-item ch-img-11";
                    case "LICENCIAMIENTO":
                        return "ch-item ch-img-13";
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

        public string GenerarImagenesPorModulo(string Modulo)
        {
            try
            {
                switch (Modulo)
                {
                    case "EMPRESAS":
                        return "AppTema/images/ico-empresas.svg";
                    case "CATÁLOGOS":
                        return "AppTema/images/ico-catalogos.svg";
                    case "ADMINISTRADOR":
                        return "AppTema/images/ico-administrador.svg";
                    case "TRABAJADOR":
                        return "AppTema/images/ico-administrador.svg";
                    case "CONFIGURACIÓN":
                        return "AppTema/images/ico-seguridad.svg";
                    case "MÉDICO":
                        return "AppTema/images/ico-medico.svg";
                    case "FÍSICO":
                        return "AppTema/images/ico-fisico.svg";
                    case "BIENESTAR INTEGRAL":
                        return "AppTema/images/ico-nutricion.svg";
                    case "REPORTES":
                        return "AppTema/images/ico-reportes.svg";
                    case "NOM-035":
                        return "AppTema/images/ico-nom.svg";
                    case "CENTRO DE NOTIFICACIONES":
                        return "AppTema/images/ico-centro-notificaciones.svg";
                    case "LICENCIAMIENTO":
                        return "AppTema/images/ico-licenciamiento.svg";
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

        protected void LnkCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx" : "WfLogin.aspx"), true);
            //Response.End();


        }

        protected void lnkAvisoPrivacidad_Click(object sender, EventArgs e)
        {
            try
            {
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                string AvisoPrivacidad = new BusEmpresas().ObtenerAvisoPrivacidad(IdEmpresa);
                lblTextoMensaje.Text = AvisoPrivacidad;
                PnlMensaje.Visible = true;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

    }
}