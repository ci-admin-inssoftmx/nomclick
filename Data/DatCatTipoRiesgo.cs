using System;
using System.Collections.Generic;
using System.Text;
using com.inssoftmx.Entity;
using System.Data;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatCatTipoRiesgo
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerCatTipoRiesgo() {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatTipoRiesgo, DescCatTipoRiesgo  FROM tb_CatTipoRiesgo");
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


        public List<EntCatTipoRiesgo> GetCatTipoRiesgo() {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerCatTipoRiesgo();
                List<EntCatTipoRiesgo> TiposDeRiesgo = new List<EntCatTipoRiesgo>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatTipoRiesgo TipoRiesgo = new EntCatTipoRiesgo();

                    TipoRiesgo.IdCatTipoRiesgo = Convert.ToInt32(dr["IdCatTipoRiesgo"]);
                    TipoRiesgo.DescCatTipoRiesgo = dr["DescCatTipoRiesgo"].ToString();
                    TiposDeRiesgo.Add(TipoRiesgo);
                }

                return TiposDeRiesgo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}