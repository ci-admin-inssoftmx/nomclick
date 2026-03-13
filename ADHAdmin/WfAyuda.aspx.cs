using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfAyuda : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                // int idEmpleado;

                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    ObtenerTituloModulo();
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Herramienta:
                            modulo.Value = Acciones.Herramienta.ToString();
                            TituloModulo("HERRAMIENTA");
                            break;
                        case Acciones.NOM035:
                            modulo.Value = Acciones.NOM035.ToString();
                            TituloModulo("NOM-035");
                            break;
                        case Acciones.PreguntasFrecuentes:
                            modulo.Value = Acciones.PreguntasFrecuentes.ToString();
                            TituloModulo("PREGUNTAS FRECUENTES");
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
    }
}