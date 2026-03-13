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
    /// Descripción breve de ServicioReporteMediciones
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicioReporteMediciones : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private EntSegmentacionOrganizacional obtenerSegmentacion(string[] parametros)
        {
            EntSegmentacionOrganizacional segmentacion = new EntSegmentacionOrganizacional();
            try
            {
                EntAccesoUsuarios accesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                segmentacion.Empleado = new EntEmpleado();
                segmentacion.Empleado.IdEmpresa = accesoUsuario.Empleado.Empresa.IdEmpresa;
                segmentacion.Generos = parametros[0];
                segmentacion.FechaInicio = parametros[1].Split('-')[0].Trim();
                segmentacion.FechaFin = parametros[1].Split('-')[1].Trim();
                segmentacion.IdUnidadNegocio = parametros[2];

            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
            return segmentacion;
        }


        /// <summary>
        /// se obtiene la cuenta de generos para el reporte de mediciones
        /// </summary>
        /// <param name="parametros"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntGenero> obtenerCuentaPorGenero(string[] parametros)
        {
            try
            {
                List<EntGenero> totalGeneros = new BusReporteMediciones().obtenerCuentaGenero(obtenerSegmentacion(parametros));
                return totalGeneros;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public List<EntDatosReportesMediciones> obtenerDatosGraficaPorReferenciaICF(string[] parametros)
        {
            try
            {
                //EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
                List<EntDatosReportesMediciones> datosGraficaReferenciaICF = new BusReporteMediciones().obtenerDatosGraficaReferenciaICF(obtenerSegmentacion(parametros));
                return datosGraficaReferenciaICF;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }

        }

        [WebMethod(EnableSession = true)]
        public List<EntDatosReportesMediciones> obtenerDatosGraficaPorReferenciaCintura(string[] parametros)
        {
            try
            {
                //EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
                List<EntDatosReportesMediciones> datosGraficaReferenciaCintura = new BusReporteMediciones().obtenerDatosGraficaReferenciaCintura(obtenerSegmentacion(parametros));
                return datosGraficaReferenciaCintura;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }

        }

        [WebMethod(EnableSession = true)]
        public List<EntMedicion> obtenerDatosExcelMediciones(string[] parametros)
        {
            try
            {
                //EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
                List<EntMedicion> datosExcelMediciones = new BusReporteMediciones().obtenerDatosExcelMediciones(obtenerSegmentacion(parametros));
                return datosExcelMediciones;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }

        }
    }
}
