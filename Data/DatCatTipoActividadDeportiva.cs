using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using com.inssoftmx.Entity;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatCatTipoActividadDeportiva
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable LlenarActividadesDeportivas() {        
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdTipoActividadDeportiva, DescActividadDeportiva FROM tb_CatTipoActividadDeportiva");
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
        public List<EntCatTipoActividadDeportiva> GetActividadesDeportivas(){
            try {
                DataTable dt = new DataTable();
                dt = LlenarActividadesDeportivas();
                List<EntCatTipoActividadDeportiva> ActividadesDeportivas = new List<EntCatTipoActividadDeportiva>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntCatTipoActividadDeportiva Actividad = new EntCatTipoActividadDeportiva();

                    Actividad.IdTipoActividadDeportiva = Convert.ToInt32(dr["IdTipoActividadDeportiva"]);
                    Actividad.DescActividadDeportiva = dr["DescActividadDeportiva"].ToString();

                    ActividadesDeportivas.Add(Actividad);

                }

                return ActividadesDeportivas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}