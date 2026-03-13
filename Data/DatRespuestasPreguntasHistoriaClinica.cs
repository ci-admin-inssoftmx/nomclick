using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatRespuestasPreguntasHistoriaClinica
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable LlenarRespuestasPreguntasHistoriaClinica(int IdHistoriaClinica) {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdRespuesta,IdPreguntaSeccion,DetalleRespuesta, IdHistoriaClinica FROM 
                             tb_RespuestasPreguntasHistoriaClinica WHERE IdHistoriaClinica = " + IdHistoriaClinica);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntRespuestasPreguntasHistoriaClinica> GetRespuestasPreguntasHistoriaClinica(int IdHistoriaClinica) {
            try {
                DataTable dt = new DataTable();
                dt = LlenarRespuestasPreguntasHistoriaClinica(IdHistoriaClinica);
                List<EntRespuestasPreguntasHistoriaClinica> ListRespuestasPreguntasHistoriaClinica = new List<EntRespuestasPreguntasHistoriaClinica>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntRespuestasPreguntasHistoriaClinica RespuestasPreguntasHistoriaClinica = new EntRespuestasPreguntasHistoriaClinica();

                    RespuestasPreguntasHistoriaClinica.IdRespuesta = Convert.ToInt32(dr["IdRespuesta"]);
                    RespuestasPreguntasHistoriaClinica.PreguntaSeccion = new EntPreguntasSeccionHistoriaClinica();
                    RespuestasPreguntasHistoriaClinica.PreguntaSeccion.IdPreguntaSeccion = Convert.ToInt32(dr["IdPreguntaSeccion"]);
                    RespuestasPreguntasHistoriaClinica.DetalleRespuesta = dr["DetalleRespuesta"].ToString();
                    RespuestasPreguntasHistoriaClinica.HistoriaClinica = new EntHistoriaClinica();
                    RespuestasPreguntasHistoriaClinica.HistoriaClinica.IdHistoriaClinica = Convert.ToInt32(dr["IdHistoriaClinica"]);


                    ListRespuestasPreguntasHistoriaClinica.Add(RespuestasPreguntasHistoriaClinica);

                }

                return ListRespuestasPreguntasHistoriaClinica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}