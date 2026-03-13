using com.inssoftmx.Entity;
using System;
using System.Web.UI.WebControls;

namespace ADHAdmin.AppTema.js
{
    public partial class WfMediciones : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                ObtenerSesionesModulo();
                ObtenerTituloModulo();
                WfBusquedaSocio1.generarImagen();

                if (!IsPostBack)
                {


                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            modulo.Value = Acciones.Alta.ToString();
                            TituloModulo("ALTA");
                            CargarEmpleado();

                            break;
                        case Acciones.Consulta:
                            modulo.Value = Acciones.Consulta.ToString();
                            TituloModulo("CONSULTA");
                            CargarEmpleado();
                            break;

                        case Acciones.Modificaciones:
                            modulo.Value = Acciones.Modificaciones.ToString();
                            TituloModulo("MODIFICACIÓN");
                            CargarEmpleado();
                            break;

                        case Acciones.Baja:
                            modulo.Value = Acciones.Baja.ToString();
                            TituloModulo("BAJA");
                            CargarEmpleado();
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

        public void CargarEmpleado()
        {
            try {
                if (Session["ListaColaborador"] != null)
                {
                    EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                    Image ImagenColaborador = (Image)WfBusquedaSocio1.FindControl("imagenColaborador");
                    ImagenColaborador.ImageUrl = "~/WfImagenes.aspx?Id=" + Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
                    Label lblNombreEmpleado = (Label)WfBusquedaSocio1.FindControl("lblnombreCompleto");
                    lblNombreEmpleado.Text = Empleado.NombreCompleto;
                    WfBusquedaSocio1.FindControl("associateContainer").Visible = true;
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