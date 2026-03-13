using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatPreguntasSeccionHistoriaClinica 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable LlenarPreguntasSeccionHistoriaClinica() {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdPreguntaSeccion, IdSeccion, DescPreguntaSeccion from  tb_PreguntasSeccionHistoriaClinica ");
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

        public List<EntPreguntasSeccionHistoriaClinica> GetPreguntasSeccionHistoriaClinica() {
            try {
                DataTable dt = new DataTable();
                dt = LlenarPreguntasSeccionHistoriaClinica();
                List<EntPreguntasSeccionHistoriaClinica> ListPreguntasSeccionHistoriaClinica = new List<EntPreguntasSeccionHistoriaClinica>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntPreguntasSeccionHistoriaClinica PreguntasSeccionHistoriaClinica = new EntPreguntasSeccionHistoriaClinica();

                    PreguntasSeccionHistoriaClinica.IdPreguntaSeccion = Convert.ToInt32(dr["IdPreguntaSeccion"]);
                    PreguntasSeccionHistoriaClinica.IdPreguntaSeccion = Convert.ToInt32(dr["IdPreguntaSeccion"]);
                    PreguntasSeccionHistoriaClinica.DescPreguntaSeccion = dr["DescPreguntaSeccion"].ToString();

                    ListPreguntasSeccionHistoriaClinica.Add(PreguntasSeccionHistoriaClinica);
                }

                return ListPreguntasSeccionHistoriaClinica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}