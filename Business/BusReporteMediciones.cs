using com.inssoftmx.Entity;
using com.inssoftmx.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusReporteMediciones
    {
        /// <summary>
        /// capa de negocio para obtener el
        /// </summary>
        /// <param name="segmentacion"></param>
        /// <returns></returns>
        public List<EntGenero> obtenerCuentaGenero(EntSegmentacionOrganizacional segmentacion)
        {
            List<EntGenero> listaGeneros = new DatReporteMediciones().obtenerLIstaCuentaGenero(segmentacion);
            return listaGeneros;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="segmentacion"></param>
        /// <returns></returns>
        public List<EntDatosReportesMediciones> obtenerDatosGraficaReferenciaICF(EntSegmentacionOrganizacional segmentacion)
        {
            List<EntDatosReportesMediciones> datosReporteGraficaReferenciaICF = new DatReporteMediciones().obtenerLIstaDatosGraficaReferenciaICF(segmentacion);
            return datosReporteGraficaReferenciaICF;
        }

        public List<EntDatosReportesMediciones> obtenerDatosGraficaReferenciaCintura(EntSegmentacionOrganizacional segmentacion)
        {
            List<EntDatosReportesMediciones> datosReporteGraficaReferenciaCintura = new DatReporteMediciones().obtenerLIstaDatosGraficaReferenciaCintura(segmentacion);
            return datosReporteGraficaReferenciaCintura;
        }

        public List<EntMedicion> obtenerDatosExcelMediciones(EntSegmentacionOrganizacional segmentacion)
        {
            List<EntMedicion> datosExcelMediciones = new DatReporteMediciones().obtenerListadatosExcelMediciones(segmentacion);
            return datosExcelMediciones;
        }
    }
}
