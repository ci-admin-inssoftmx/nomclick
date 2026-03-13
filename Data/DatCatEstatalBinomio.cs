using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatEstatalBinomio 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerEstatalBinomio(int idTerritorio,int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select estatal.IdCatEstatalBinomio,estatal.DescCatEstatalBinomio from tb_CatEstatalBinomio as estatal " +
                                 "inner join tb_CatTerritorio as terri on terri.IdCatTerritorio = estatal.IdCatTerritorio " +
                                 "where terri.IdCatTerritorio = " + idTerritorio + " and estatal.idEmpresa=" + idEmpresa + " and terri.idEmpresa="+ idEmpresa + " order by estatal.DescCatEstatalBinomio asc ");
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
        public List<EntCatEstatalBinomio> GetListEntCatEstatalBinomio(int idTerritorio,int idEmpresa)
        {
            try {
                DataTable table = ObtenerEstatalBinomio(idTerritorio, idEmpresa);
                List<EntCatEstatalBinomio> lst = new List<EntCatEstatalBinomio>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatEstatalBinomio EntEmp = new EntCatEstatalBinomio();
                    EntEmp.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    EntEmp.DescCatEstatalBinomio = Convert.ToString(dr["DescCatEstatalBinomio"]);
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