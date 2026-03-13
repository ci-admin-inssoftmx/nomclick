using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCodigosPostales 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public List<EntCodigosPostales> GetColonias(string CodigoPostal)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerColonias(CodigoPostal);
                List<EntCodigosPostales> LstColonias = new List<EntCodigosPostales>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCodigosPostales CodigosPostales = new EntCodigosPostales();
                    CodigosPostales.IdColonia = dr["IdColonia"].ToString();
                    CodigosPostales.DescColonia = dr["DescColonia"].ToString();
                    LstColonias.Add(CodigosPostales);
                }
                return LstColonias;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerColonias(string CodigoPostal)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdColonia, DescColonia ");
                    Query.Append("FROM dbo.tb_CodigosPostales ");
                    Query.Append("WHERE CodigoPostal = '" + CodigoPostal + "'");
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

        public EntCodigosPostales GetDireccion(string CodigoPostal, string IdColonia)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerDireccion(CodigoPostal, IdColonia);
                EntCodigosPostales entCodigosPostales = new EntCodigosPostales();
                foreach (DataRow dr in dt.Rows)
                {
                    entCodigosPostales.IdCP = Convert.ToInt32(dr["IdCP"]);
                    entCodigosPostales.CodigoPostal = dr["CodigoPostal"].ToString();
                    entCodigosPostales.DescColonia = dr["DescColonia"].ToString();
                    entCodigosPostales.DescDelegacionMunicipio = dr["DescDelegMunic"].ToString();
                    entCodigosPostales.DescCiudad = dr["DescCiudad"].ToString();
                    entCodigosPostales.DescEstado = dr["DescEstado"].ToString();
                    entCodigosPostales.DescPais = dr["DescPais"].ToString();
                }
                return entCodigosPostales;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerDireccion(string CodigoPostal, string IdColonia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCP, CodigoPostal, DescColonia, DescDelegMunic, DescCiudad, DescEstado, DescPais ");
                    Query.Append("FROM dbo.tb_CodigosPostales ");
                    Query.Append("WHERE CodigoPostal = '" + CodigoPostal + "'");
                    Query.Append("AND IdColonia = '" + IdColonia + "'");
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

        public int ObtenerIdcodigoPostal(string CodigoPostal, string IdColonia)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCP FROM dbo.tb_CodigosPostales ");
                    Query.Append("WHERE CodigoPostal = '" + CodigoPostal + "'");
                    Query.Append("AND IdColonia = '" + IdColonia + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdCodigoPostal = 0;
                    connection.Open();
                    IdCodigoPostal = Convert.ToInt32(com.ExecuteScalar());

                    return IdCodigoPostal;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
