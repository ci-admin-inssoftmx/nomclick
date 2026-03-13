using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatCategoria 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene datos para llenar DropDownList Categoria
        public DataTable ObtenerCategoria()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCategoria, DescCategoria from tb_CatCategoria order by DescCategoria asc");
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
        public List<EntCatCategoria> GetListCategoria()
        {
            try {
                DataTable table = ObtenerCategoria();
                List<EntCatCategoria> lst = new List<EntCatCategoria>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatCategoria EntCat = new EntCatCategoria();
                    EntCat.IdCategoria = Convert.ToInt32(dr["IdCategoria"]);
                    EntCat.DescCategoria = Convert.ToString(dr["DescCategoria"]);

                    lst.Add(EntCat);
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