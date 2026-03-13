using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatAreaDeSalud 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerAreadeSalud(int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAreaSalud, DescCatAreaSalud from tb_CatAreadeSalud where idEmpresa="+ idEmpresa + " order by DescCatAreaSalud asc");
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
        public List<EntCatAreaDeSalud> GetListAreadeSalud(int idEmpresa)
        {
            try {
                DataTable table = ObtenerAreadeSalud(idEmpresa);
                List<EntCatAreaDeSalud> lst = new List<EntCatAreaDeSalud>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatAreaDeSalud EntArea = new EntCatAreaDeSalud();
                    EntArea.IdCatAreaSalud = Convert.ToInt32(dr["IdCatAreaSalud"]);
                    EntArea.DescCatAreaSalud = Convert.ToString(dr["DescCatAreaSalud"]);

                    lst.Add(EntArea);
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