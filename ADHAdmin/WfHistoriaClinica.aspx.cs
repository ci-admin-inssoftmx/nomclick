using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI.WebControls;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfHistoriaClinica : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;

       
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                WfBusquedaSocio1.generarImagen(); //carga usuario que se busco
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    ObtenerTituloModulo();               
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:                          
                            modulo.Value = Acciones.Alta.ToString();
                            TituloModulo("ALTA");                           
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
                    CargarEmpleado();
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);            
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        public void CargarEmpleado()
        {
            try
            {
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
