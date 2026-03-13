using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatTipoReto
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerTipoReto()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdTipoReto, Descripcion from tb_TipoReto order by Descripcion asc");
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
        public List<EntTipoReto> GetListTipoReto()
        {
            try {
                DataTable table = ObtenerTipoReto();
                List<EntTipoReto> lst = new List<EntTipoReto>();
                foreach (DataRow dr in table.Rows)
                {
                    EntTipoReto EntTR = new EntTipoReto();
                    EntTR.IdTipoReto = Convert.ToInt32(dr["IdTipoReto"]);
                    EntTR.Descripcion = Convert.ToString(dr["Descripcion"]);

                    lst.Add(EntTR);

                }
                return lst;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}