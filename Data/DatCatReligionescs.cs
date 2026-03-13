using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatReligionescs
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene datos para llenar DropDownList Religiones
        public DataTable ObtenerReligion()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatReligion, DescCatReligion  from tb_CatReligiones WHERE IdCatReligion NOT IN (0) order by DescCatReligion asc");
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
        public List<EntCatReligiones> GetListReligiones()
        {
            try {
                DataTable table = ObtenerReligion();
                List<EntCatReligiones> lstReligion = new List<EntCatReligiones>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatReligiones EntEmp = new EntCatReligiones();
                    EntEmp.IdCatReligion = Convert.ToInt32(dr["IdCatReligion"]);
                    EntEmp.DescCatReligion = Convert.ToString(dr["DescCatReligion"]);

                    lstReligion.Add(EntEmp);
                }

                return lstReligion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}