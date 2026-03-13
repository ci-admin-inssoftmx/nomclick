using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatDivision
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerDivision(int idAreaSalud, int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatDivision,DescCatDivision from tb_CatDivision as div " +
                                  "inner join tb_CatAreadeSalud as area on area.IdCatAreaSalud = div.IdCatAreaSalud " +
                                  "where area.IdCatAreaSalud = " + idAreaSalud + " and area.IdEmpresa = " + idEmpresa + " and div.IdEmpresa = " + idEmpresa + " " +
                                  "order by DescCatDivision asc ");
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
        public List<EntCatDivision> GetListDivision(int idAreaSalud, int idEmpresa)
        {
            try
            {
                DataTable table = ObtenerDivision(idAreaSalud, idEmpresa);
                List<EntCatDivision> lst = new List<EntCatDivision>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatDivision EntEmp = new EntCatDivision();
                    EntEmp.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                    EntEmp.DescCatDivision = Convert.ToString(dr["DescCatDivision"]);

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