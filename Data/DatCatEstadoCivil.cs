using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatEstadoCivil
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Ddl EstadoCivil
        //Obtiene datos para llenar DropDownList EstadoCivil
        public DataTable ObtenerEstadoCivil()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatEstadoCivil, DescCatEstadoCivil from tb_CatEstadoCivil WHERE IdCatEstadoCivil NOT IN (0) order by DescCatEstadoCivil asc");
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
        public List<EntCatEstadoCivil> GetListEstadoCivil()
        {
            try {
                DataTable table = ObtenerEstadoCivil();
                List<EntCatEstadoCivil> lst = new List<EntCatEstadoCivil>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatEstadoCivil EntEmp = new EntCatEstadoCivil();
                    EntEmp.IdCatEstadoCivil = Convert.ToInt32(dr["IdCatEstadoCivil"]);
                    EntEmp.DescCatEstadoCivil = Convert.ToString(dr["DescCatEstadoCivil"]);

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