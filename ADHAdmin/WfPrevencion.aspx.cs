using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfPrevencion : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int idEventoTrabajador;
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                idEventoTrabajador = 112;
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
              
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case LlenaControles.Acciones.Alta:
                            TituloModulo("ALTA");
                            modulo.Value = Acciones.Alta.ToString();
                            asignarValoresPlanAccion();
                            break;
                        case Acciones.Baja:
                            TituloModulo("BAJA");
                            modulo.Value = Acciones.Baja.ToString();
                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA");
                            modulo.Value = Acciones.Consulta.ToString();
                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN");
                            modulo.Value = Acciones.Modificaciones.ToString();
                            asignarValoresPlanAccion();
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

        private void asignarValoresPlanAccion() {
            string idRecomendacionGeneral = getStringValueFromRequest("idRecomendacionGeneral");
            string idPlanAccion = getStringValueFromRequest("idPlanDeAccion");
            string tipoRecomendacion = getStringValueFromRequest("tipoRecomendacion");
            string tipoAccion = getStringValueFromRequest("tipoAccion");
            string idNivel = getStringValueFromRequest("idNivel");
            string idRecomendacionCatalogo = getStringValueFromRequest("idRecomendacionCatalogo");
            string modulo = getStringValueFromRequest("modulo");
            string idCicloEvaluacion = getStringValueFromRequest("idCicloEvaluacion");
            string descEstatus = getStringValueFromRequest("descEstatus");
            string desClasificacion = getStringValueFromRequest("desClasificacion");

            hiddenIdRecomendacionGeneral.Value = idRecomendacionGeneral;
            hiddenIdPlanAccion.Value = idPlanAccion;
            hiddenTipoRecomendacion.Value = tipoRecomendacion;
            hiddenTipoAccion.Value = tipoAccion;
            hiddenIdNivel.Value = idNivel;
            hiddenIdRecomendacionCatalogo.Value = idRecomendacionCatalogo;
            hiddenModulo.Value = modulo;
            hiddenIdCicloEvaluacion.Value = idCicloEvaluacion;
            hiddenDescEstatus.Value = descEstatus;
            hiddendDesClasificacion.Value = desClasificacion;
        }
        private string getStringValueFromRequest(string key) {
            return !string.IsNullOrEmpty(Request.Form[key]) ? Convert.ToString(Request.Form[key]) : "";
        }
       
    }

}