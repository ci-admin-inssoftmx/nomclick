using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatTerritorio 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerTerritorio(int idDivision,int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select terri.IdCatTerritorio,terri.DescCatTerritorio from tb_CatTerritorio as terri " +
                                 "inner join tb_CatDivision as div on terri.IdCatDivision = div.IdCatDivision " +
                                 "where div.IdCatDivision = " + idDivision + " and terri.idEmpresa="+idEmpresa+" and div.idEmpresa="+idEmpresa+"  order by terri.DescCatTerritorio asc ");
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
        public List<EntCatTerritorio> GetListTerritorio(int idDivision, int idEmpresa)
        {
            try {
                DataTable table = ObtenerTerritorio(idDivision,idEmpresa);
                List<EntCatTerritorio> lst = new List<EntCatTerritorio>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatTerritorio EntEmp = new EntCatTerritorio();
                    EntEmp.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                    EntEmp.DescCatTerritorio = Convert.ToString(dr["DescCatTerritorio"]);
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