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
   public class BusAntecedentesLaborales
    {
        public int InsertarAntecedentesLaboralesSinInfo(int IdEmpleado)
        {

            int eliminaAntecedenteslaborales = new DatAntecedentesLaborales().EliminaAntecedentesLaborales(IdEmpleado);
            int HistoriaClinica = new DatAntecedentesLaborales().InsertarAntecedentesLaboralesSinInfo(IdEmpleado);
            return HistoriaClinica;

        }

        public int UpdateAntecedentesLaboralesSinInfo(int IdEmpleado)
        {
            int HistoriaClinica = new DatAntecedentesLaborales().UpdateAntecedentesLaboralesSinInfo(IdEmpleado);
            return HistoriaClinica;
        }
        public int InsertarAntecedentesLaborales(List<EntAntecedentesLaborales> insertLaboral, int regresoIdEmpleado)
        {
            int eliminaAntecedenteslaborales = new DatAntecedentesLaborales().EliminaAntecedentesLaborales(regresoIdEmpleado);

            int HistoriaClinica = new DatAntecedentesLaborales().InsertarAntecedentesLaborales(insertLaboral, regresoIdEmpleado);
            return HistoriaClinica;
        }

        public int InsertarRespuestasHistoriaClinica(List<EntRespuestasPreguntasHistoriaClinica>  ListEntRespuestas, int IdHistoriaClinica)
        {

            int HistoriaClinica = new DatAntecedentesLaborales().InsertarRespuestasPregutasHistoriaClinica(ListEntRespuestas, IdHistoriaClinica);
            return HistoriaClinica;
        }

        public int UpdateRespuestasHistoriaClinica(List<EntRespuestasPreguntasHistoriaClinica> ListEntRespuestas,  int IdHistoriaClinica)
        {
            int HistoriaClinica = new DatAntecedentesLaborales().UpdateRespuestasPregutasHistoriaClinica(ListEntRespuestas, IdHistoriaClinica);
            return HistoriaClinica;
        }
        

        public List<EntAntecedentesLaborales> lstAntecedentesLaboralesMof(int IdEmpleado)
        {
            List<EntAntecedentesLaborales> lst = new DatAntecedentesLaborales().lstSelectModLab(IdEmpleado);
            return lst;
        }

        public int UpdateAntecedentesLaborales(List<EntAntecedentesLaborales> insertLaboral, int IdEmpleado)
        {
            int HistoriaClinica = new DatAntecedentesLaborales().updateAntecedentesLaborales(insertLaboral, IdEmpleado);
            return HistoriaClinica;
        }


        public int GetInsertEmpleadoHistoriaClinica(EntEmpleado EntEmpleado)
        {
            int HistoriaClinica = new DatAntecedentesLaborales().InsertEmpleadoHistoriaClinica(EntEmpleado);
            if (HistoriaClinica == 1)
            {
                DataTable dt = new DatAntecedentesLaborales().GetIdEmpleadoHistoriaClinica(EntEmpleado);
                if (dt.Rows.Count != 0)
                {
                    HistoriaClinica = int.Parse(dt.Rows[0][0].ToString());
                }
            }
            return HistoriaClinica;
        }


        public int GetInsertEmpleadoTemporal(EntEmpleado EntEmpleado)
        {
            int HistoriaClinica = new DatAntecedentesLaborales().InsertEmpleadoTemporal(EntEmpleado);
            if (HistoriaClinica == 1)
            {
                DataTable dt = new DatAntecedentesLaborales().GetIdEmpleadoTempral(EntEmpleado);
                if (dt.Rows.Count != 0)
                {
                    HistoriaClinica = int.Parse(dt.Rows[0][0].ToString());
                }
            }
            return HistoriaClinica;
        }
    }
}
