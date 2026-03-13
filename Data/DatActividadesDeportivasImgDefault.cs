using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatActividadesDeportivasImgDefault
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable LlenarEntActividadesDeportivasImgDefault() {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Fotografia, IdImageDefault FROM  tb_ActividadesDeportivasImgDefault");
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

        public List<EntActividadesDeportivasImgDefault> GetActividadesDeportivasImgDefault()
        {
            try {
                List<EntActividadesDeportivasImgDefault> ImageDefault = new List<EntActividadesDeportivasImgDefault>();
                DataTable dt = new DataTable();
                dt = LlenarEntActividadesDeportivasImgDefault();

                foreach (DataRow dr in dt.Rows)
                {
                    EntActividadesDeportivasImgDefault Img = new EntActividadesDeportivasImgDefault();
                    Img.Fotografia = (byte[])dr["Fotografia"];
                    Img.IdImageDefault = Convert.ToInt32(dr["IdImageDefault"]);
                    Img.FotografiaString = Convert.ToBase64String(Img.Fotografia);
                    ImageDefault.Add(Img);
                }

                return ImageDefault;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}