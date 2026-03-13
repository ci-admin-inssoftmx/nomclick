using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using com.inssoftmx.Entity.CarpetaDigital;

namespace com.inssoftmx.Business
{


    public class BusCarpetaDigital
    {
        public InfoCarpetaDigital obtenerInformacionCarpetaDigital(int idEmpresa, int alcance, int tipoReporte, string idCentroTrabajo)
        {
            return new DatCarpetaDigital().obtenerInformacionCarpetaDigital(idEmpresa, alcance, tipoReporte, idCentroTrabajo);
        }

        public int obtenertrabajadoresActivos(EntResumenEjecutivo solicitud) {
            return new DatCarpetaDigital().obtenertrabajadoresActivos(solicitud);
        }

        public EntResumenEjecutivo obtenerInformacionGeneralExcel(EntResumenEjecutivo solicitud) {
            return new DatCarpetaDigital().obtenerInformacionGeneralExcel(solicitud);
        }

        public EntResumenEjecutivo obtenerReporteResumenEjecutivo(EntResumenEjecutivo solicitud)
        {
            return new DatCarpetaDigital().obtenerReporteResumenEjecutivo(solicitud);
        }

        /// <summary>
        /// Recupera la informacion del reporte en formato json.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroTrabajo">Conjunto de centros de trabajo separados por comas.</param>
        /// <param name="alcance">Identificador del alcance, 1 = total, 2 = muestra.</param>
        /// <param name="tipoReporte">Identificador del reporte, 1 = ejecutivo, 2 = evidencias.</param>
        /// <returns>JSON con la informacion del reporte.</returns>
        public string obtenerInfoReporteEvidencias(int idEmpresa, string idCentroTrabajo, int alcance, int tipoReporte)
        {
            return new DatCarpetaDigital().obtenerInfoReporteEvidencias(idEmpresa, idCentroTrabajo, alcance, tipoReporte);
        }
    }
}
