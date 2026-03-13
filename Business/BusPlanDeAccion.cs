using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusPlanDeAccion
    {
        public EntPanelGeneral obtenerCalculoMuestraMinimaAvance(int idEvaluacion, int idAlcance)
        {
            return new DatPlanDeAccion().obtenerCalculoMuestraMinimaAvance(idEvaluacion, idAlcance);
        }

        public EntPlanDeAccion generaPlandeAccion(EntPlanDeAccion solicitud) {
            return new DatPlanDeAccion().generarPlanDeAccion(solicitud);
        }

        public int generaComplementoPlandeAccion(EntPlanDeAccion solicitud)
        {
            return new DatPlanDeAccion().generaComplementoPlandeAccion(solicitud);
        }

        public bool eliminarRecomendacion(int idRecomendacion, string tipoRecomendacion)
        {
            return new DatPlanDeAccion().eliminarRecomendacion(idRecomendacion, tipoRecomendacion);
        }

        public List<EntInfoGeneralPlanAccion> obtenerInfoGeneralPlanesAccion(int idEvaluacion, int proceso, int accion)
        {
            return new DatPlanDeAccion().obtenerInfoGeneralPlanesAccion(idEvaluacion, proceso, accion);
        }

        public bool exitosaBajaPlanAccion(string planAccion, int idEvaluacion)
        {
            return new DatPlanDeAccion().exitosaBajaPlanAccion(planAccion, idEvaluacion);
        }

        public List<EntRecomencionesPlanAccion> obtenerDetalleConsultaPlanAccion(int idPlanAccion, int proceso, int accion)
        {
            return new DatPlanDeAccion().obtenerDetalleConsultaPlanAccion(idPlanAccion, proceso, accion);
        }

        public EntPlanDeAccion obtenerInformacionGeneralPlanDeAccion(int idPlanDeAccion)
        {
            return new DatPlanDeAccion().obtenerInformacionGeneralPlanDeAccion(idPlanDeAccion);
        }


        public EntRecomencionesPlanAccion obtenerRecomendacionPlanAccion(EntRecomencionesPlanAccion solicitud)
        {
            return new DatPlanDeAccion().obtenerRecomendacionPlanAccion(solicitud);
        }

        public byte[] obtenerLogoEmpresaPorIdPlan(int idPlanAccion)
        {
            return new DatPlanDeAccion().obtenerLogoEmpresaPorIdPlan(idPlanAccion);
        }

        public List<EntEmpleado> obtenerPersonalInvolucrado(EntRecomencionesPlanAccion solicitud)
        {

            return new DatPlanDeAccion().obtenerPersonalInvolucrado(solicitud);
        }
    }
}
