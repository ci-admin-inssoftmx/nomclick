using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System.Web.Services;
using com.inssoftmx.Entity.CarpetaDigital;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceCarpetaDigital
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCarpetaDigital : System.Web.Services.WebService
    {
         BusCarpetaDigital busCarpetaDigital = new BusCarpetaDigital();
        [WebMethod(EnableSession = true)]
        public InfoCarpetaDigital obtenerInformacionCarpetaDigital(int idEmpresa, int alcance,int tipoReporte,string idCentroTrabajo)
        {
            InfoCarpetaDigital infoCarpetaDigital  = new BusCarpetaDigital().obtenerInformacionCarpetaDigital(idEmpresa,alcance,tipoReporte,idCentroTrabajo);
            return infoCarpetaDigital;
        }


        public EntResumenEjecutivo obtenerResumenEjecutivo(EntResumenEjecutivo solicitud)
        {
            int trabajadoresActivos = busCarpetaDigital.obtenertrabajadoresActivos(solicitud);
            solicitud.trabajadoresActivos = trabajadoresActivos;
            solicitud = busCarpetaDigital.obtenerInformacionGeneralExcel(solicitud);
            solicitud = busCarpetaDigital.obtenerReporteResumenEjecutivo(solicitud);

            return solicitud;
        }

        /// <summary>
        /// Recupera la informacion del reporte en formato json.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroTrabajo">Conjunto de centros de trabajo separados por comas.</param>
        /// <param name="alcance">Identificador del alcance, 1 = total, 2 = muestra.</param>
        /// <param name="tipoReporte">Identificador del reporte, 1 = ejecutivo, 2 = evidencias.</param>
        /// <returns>JSON con la informacion del reporte.</returns>
        [WebMethod(EnableSession = true)]
        public string obtenerInfoReporteEvidencias(int idEmpresa, string idCentroTrabajo, int alcance, int tipoReporte)
        {
            return new BusCarpetaDigital().obtenerInfoReporteEvidencias(idEmpresa, idCentroTrabajo, alcance, tipoReporte);
        }

    }
}
