using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatEscolaridades
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene datos para llenar DropDownList Escolaridad
        public DataTable ObtenerEscolaridad()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatEscolaridad, DescCatEscolaridad from tb_CatEscolaridades WHERE IdCatEscolaridad NOT IN (0) order by DescCatEscolaridad asc");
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
        public List<EntCatEscolaridades> GetListEscolaridad()
        {
            try {
                DataTable table = ObtenerEscolaridad();
                List<EntCatEscolaridades> lst = new List<EntCatEscolaridades>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatEscolaridades EntEmp = new EntCatEscolaridades();
                    EntEmp.IdCatEscolaridad = Convert.ToInt32(dr["IdCatEscolaridad"]);
                    EntEmp.DescCatEscolaridad = Convert.ToString(dr["DescCatEscolaridad"]);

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