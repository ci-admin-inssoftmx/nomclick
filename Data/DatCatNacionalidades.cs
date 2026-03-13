using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatNacionalidades
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene datos para llenar DropDownList Nacionalidad
        public DataTable ObtenerNacionalidad()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatNacionalidad, DescCatNacionalidad from tb_CatNacionalidades WHERE IdCatNacionalidad NOT IN (0) order by DescCatNacionalidad asc");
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
        public List<EntCatNacionalidades> GetListNacionalidad()
        {
            try {
                DatEmpleado Dat = new DatEmpleado();
                DataTable table = ObtenerNacionalidad();
                List<EntCatNacionalidades> lst = new List<EntCatNacionalidades>();
                foreach (DataRow dr in table.Rows)
                {
                    EntCatNacionalidades EntEmp = new EntCatNacionalidades();
                    EntEmp.IdCatNacionalidad = Convert.ToInt32(dr["IdCatNacionalidad"]);
                    EntEmp.DescCatNacionalidad = Convert.ToString(dr["DescCatNacionalidad"]);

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