using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatRegionPlanta
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerRegionPlanta(int idEstatal, int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select region.IdCatRegionPlanta,region.DescCatRegionPlanta from tb_CatRegionPlanta as region " +
                                 "inner join tb_CatEstatalBinomio as estatal on region.IdCatEstatalBinomio = estatal.IdCatEstatalBinomio " +
                                 "where estatal.IdCatEstatalBinomio = " + idEstatal + " and region.idEmpresa=" + idEmpresa + " and estatal.idEmpresa=" + idEmpresa + " order by region.DescCatRegionPlanta asc ");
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
        public List<EntCatRegionPlanta> GetListRegionPlanta(int idEstatal, int idEmpresa)
        {
            try
            {
                DataTable table = ObtenerRegionPlanta(idEstatal, idEmpresa);
                List<EntCatRegionPlanta> lst = new List<EntCatRegionPlanta>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatRegionPlanta EntEmp = new EntCatRegionPlanta();
                    EntEmp.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    EntEmp.DescCatRegionPlanta = Convert.ToString(dr["DescCatRegionPlanta"]);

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