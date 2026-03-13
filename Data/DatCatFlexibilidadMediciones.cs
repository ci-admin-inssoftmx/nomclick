using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatFlexibilidadMediciones
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable CargarCatFlexibilidadMediciones()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append(@"SELECT IdCatFlexibilidad, DescCatFlexibilidad, ICFFlexibilidad, ReferenciaFlexibilidad 
                         FROM tb_CatFlexibilidadMediciones ORDER BY IdCatFlexibilidad DESC");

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

        public List<EntCatFlexibilidadMediciones> ListCatFlexibildiadMediciones()
        {
            try {
                List<EntCatFlexibilidadMediciones> FlexibilidadMediciones = new List<EntCatFlexibilidadMediciones>();
                DataTable dt = new DataTable();
                dt = CargarCatFlexibilidadMediciones();

                foreach (DataRow dr in dt.Rows)
                {
                    EntCatFlexibilidadMediciones Flexibilidad = new EntCatFlexibilidadMediciones();
                    Flexibilidad.IdCatFlexibilidad = Convert.ToInt32(dr["IdCatFlexibilidad"]);
                    Flexibilidad.DescCatFlexibilidad = dr["DescCatFlexibilidad"].ToString();
                    Flexibilidad.ICFFlexibilidad = Convert.ToInt32(dr["ICFFlexibilidad"]);
                    Flexibilidad.ReferenciaFlexibilidad = dr["ReferenciaFlexibilidad"].ToString();
                    FlexibilidadMediciones.Add(Flexibilidad);
                }

                return FlexibilidadMediciones;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}