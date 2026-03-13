using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatNivelPuesto 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerEntCatNivelPuesto()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select nivel.IdCatNivelPuesto,nivel.DescCatNivelPuesto from tb_CatNivelPuesto as nivel " +
                                 "order by nivel.DescCatNivelPuesto asc");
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
        public List<EntCatNivelPuesto> GetLisEntCatNivelPuesto()
        {
            try {
                DataTable table = ObtenerEntCatNivelPuesto();
                List<EntCatNivelPuesto> lst = new List<EntCatNivelPuesto>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatNivelPuesto EntEmp = new EntCatNivelPuesto();
                    EntEmp.IdCatNivelPuesto = Convert.ToInt32(dr["IdCatNivelPuesto"]);
                    EntEmp.DescCatNivelPuesto = Convert.ToString(dr["DescCatNivelPuesto"]);

                    lst.Add(EntEmp);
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
