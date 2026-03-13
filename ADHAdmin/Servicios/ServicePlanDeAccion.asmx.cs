using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServicePlanDeAccion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePlanDeAccion : System.Web.Services.WebService
    {
        private const int MASCULINO = 1;
        private const int FEMENINO = 2;
        private BusPlanDeAccion busPlanDeAccion = new BusPlanDeAccion();

        [WebMethod]
        public List<EntPanelGeneral> obtenerAvancesGuiasDeReferencia(EntPanelGeneral solicitud)
        {
            List<EntGuiaReferencia> listaDeGuias = new BusIdentificacion().obtenerGuiasDeReferencia(solicitud.idEmpresa, solicitud.idCentroDeTrabajo);
            List<EntPanelGeneral> listaGeneral = new List<EntPanelGeneral>();

            foreach (EntGuiaReferencia guia in listaDeGuias)
            {
                EntPanelGeneral respuesta = busPlanDeAccion.obtenerCalculoMuestraMinimaAvance(solicitud.idEvaluacion, guia.idGuia);
                respuesta.idGuia = guia.idGuia;
                listaGeneral.Add(respuesta);
            }

            if (listaGeneral != null && listaDeGuias.Count > 1)
            {
                int idAlcance = 4; // Integral
                EntPanelGeneral respuesta = busPlanDeAccion.obtenerCalculoMuestraMinimaAvance(solicitud.idEvaluacion, idAlcance);
                respuesta.idGuia = idAlcance;

                listaGeneral.Add(respuesta);
            }
            return listaGeneral;
        }

        [WebMethod]
        public EntPlanDeAccion generarPlanDeAccion(EntPlanDeAccion solicitud)
        {
            EntPlanDeAccion plandeAccion = null;

            if (esSolicitudValida(solicitud))
            {
                plandeAccion = generarNuevoPlanDeAccion(solicitud);
            }

            return plandeAccion;
        }

        private bool esSolicitudValida(EntPlanDeAccion solicitud) {
            return solicitud.idEmpresa > 0 && solicitud.idCentroDeTrabajo > 0
                && solicitud.idEvaluacion > 0 && solicitud.tipoDeOpcionPlan > 0
                && solicitud.alcancePlanAccion > 0;

        }

        private EntPlanDeAccion generarNuevoPlanDeAccion(EntPlanDeAccion solicitud)
        {
            return busPlanDeAccion.generaPlandeAccion(solicitud);
        }

        private int generarComplementoPlanDeAccion(EntPlanDeAccion solicitud)
        {
            return busPlanDeAccion.generaComplementoPlandeAccion(solicitud);

        }

        [WebMethod]
        public bool eliminarRecomendacion(int idRecomendacion, string tipoRecomendacion)
        {
            return busPlanDeAccion.eliminarRecomendacion(idRecomendacion, tipoRecomendacion);
        }

        [WebMethod]
        public List<EntInfoGeneralPlanAccion> obtenerInfoGeneralPlanesAccion(int idEvaluacion, int proceso, int accion)
        {
            return busPlanDeAccion.obtenerInfoGeneralPlanesAccion(idEvaluacion, proceso, accion);
        }

        [WebMethod]
        public bool exitosaBajaPlanAccion(string planAccion, int idEvaluacion)
        {
            return busPlanDeAccion.exitosaBajaPlanAccion(planAccion,idEvaluacion);
        }
        
        [WebMethod]
        public List<EntRecomencionesPlanAccion> obtenerDetalleConsultaPlanAccion(int idPlanAccion, int proceso, int accion)
        {
            return busPlanDeAccion.obtenerDetalleConsultaPlanAccion(idPlanAccion, proceso, accion);
        }

        [WebMethod]
        public EntPlanDeAccion obtenerInformacionGeneralPlanDeAccion(int idPlanDeAccion)
        {
            return busPlanDeAccion.obtenerInformacionGeneralPlanDeAccion(idPlanDeAccion);
        }
        [WebMethod]
        public EntRecomencionesPlanAccion obtenerRecomendacionPlanAccion(EntRecomencionesPlanAccion solicitud)
        {
            EntRecomencionesPlanAccion entRecomencionesPlanAccion = new EntRecomencionesPlanAccion();
            if (esSolicitudValida(solicitud)) {
                entRecomencionesPlanAccion = busPlanDeAccion.obtenerRecomendacionPlanAccion(solicitud);
            }
            return entRecomencionesPlanAccion;
        }

        private bool esSolicitudValida(EntRecomencionesPlanAccion solicitud) {
            return solicitud.idPlanAccion > 0 && solicitud.idPlanAccionRecomendacion > 0
                && !String.IsNullOrEmpty(solicitud.tipoRecomendacion) && solicitud.idNivelPrioridad > 0;
        }
    }

}
