using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatCatTipoFiltroPlanFisico 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerCatTipoFiltroPlanFisico()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdCatTipoFiltroPlanFisico,DescTipoFiltroPlanFisico FROM tb_CatTipoFiltroPlanFisico");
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

        public List<EntCatTipoFiltroPlanFisico> GetCatTipoFiltroPlanFisico()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerCatTipoFiltroPlanFisico();
                List<EntCatTipoFiltroPlanFisico> ListTipoFiltro = new List<EntCatTipoFiltroPlanFisico>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntCatTipoFiltroPlanFisico TipoFiltro = new EntCatTipoFiltroPlanFisico();

                    TipoFiltro.IdCatTipoFiltroPlanFisico = Convert.ToInt32(dr["IdCatTipoFiltroPlanFisico"]);
                    TipoFiltro.DescTipoFiltroPlanFisico = dr["DescTipoFiltroPlanFisico"].ToString();
                    ListTipoFiltro.Add(TipoFiltro);
                }

                return ListTipoFiltro;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}