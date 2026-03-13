using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
   public class BusHitoriaClinica
    {
        public List<EntHistoriaClinicaTipos> listaTipos()
        {
            List<EntHistoriaClinicaTipos> lista = new DatHistoriaClinica().ListaTipos();
            return lista;
        }

        public EntHistoriaClinica GetHistoriaClinicaPorId(int IdHistoriaClinica) {

            EntHistoriaClinica HistoriaClinica = new DatHistoriaClinica().GetHistoriaClinicaPorIdDat(IdHistoriaClinica);
            return HistoriaClinica;
        }

        public int InsertarHistoriaClinica(EntHistoriaClinica EntHistoria)
        {
            int HistoriaClinica = new DatHistoriaClinica().InsertHistoria(EntHistoria);
            if (HistoriaClinica == 1)
            {
                HistoriaClinica = new DatHistoriaClinica().GetIdtHistoria(EntHistoria);
            }
            return HistoriaClinica;
        }
        public List<EntHistoriaClinica> ConsultaHIstoria(int IdEmpleado)
        {
            List<EntHistoriaClinica> lstConsultaHistorica = new DatHistoriaClinica().lstCosultaHistoria(IdEmpleado);
            return lstConsultaHistorica;
        }

      
        public EntHistoriaClinica LstConsultaHistorit(int idHistoria)
        {
            EntHistoriaClinica lstHC = new DatHistoriaClinica().LstLLenarDatosHistoria(idHistoria);
            return lstHC;
        }
        public int updateHistoriaClinica(EntHistoriaClinica EntHistoria,  int idHistoriaClinica)
        {
            //Valido si la historia termino  
            DataTable dt = new DataTable();
            dt = new DatHistoriaClinica().LlenarHistoriaClinicaPorId(idHistoriaClinica);

            int terminaHistoria = int.Parse(dt.Rows[0]["idTerminaHistoria"].ToString());
           
            if (terminaHistoria == 2)
            {
                //Ya esta terminado
                EntHistoria.IdTerminaHistoria = terminaHistoria;
            }

            int HistoriaClinica = new DatHistoriaClinica().UpdateHistoria(EntHistoria,  idHistoriaClinica);
            return idHistoriaClinica;
        }

        public int DatosFechaHistoria(int IdEmpleado,string fecha)
        {
            int lstHC = new DatHistoriaClinica().DatosValidacionFechaHistoria(IdEmpleado,fecha);
            return lstHC;
        }


        public List<EntHistoriaClinica> ConsultaHIstoriaTerminada(int IdEmpleado, String fecha)
        {
            List<EntHistoriaClinica> lstConsultaHistorica = new DatHistoriaClinica().lstCosultaHistoriaTerminada(IdEmpleado, fecha);
            return lstConsultaHistorica;
        }

        /// <summary>
        /// Metodo para consultar configuraciones generales de historia clinica.
        /// </summary>
        /// <returns></returns>
        public List<Dictionary<string,string>> ConfiguracionesGenerales()
        {
            DatHistoriaClinica hc = new DatHistoriaClinica();
            DataTable dt = hc.configuracionesGenerales();
            List<Dictionary<string, string>> listaConfiguracion = new List<Dictionary<string, string>>();
            foreach (DataRow dr in dt.Rows)
            {
                Dictionary<string, string> fila = new Dictionary<string, string>();
                foreach (DataColumn dc in dt.Columns)
                {
                    fila.Add(dc.ColumnName, dr[dc].ToString());
                }
                listaConfiguracion.Add(fila);
            }
            return listaConfiguracion;
        }

        public List<EntHistoriaClinica> ConsultaMedico(int idHistoria)
        {
            List<EntHistoriaClinica> lstConsultaMedico = new DatHistoriaClinica().lstConsultaMedico(idHistoria);
            return lstConsultaMedico;
        }
    }
}
