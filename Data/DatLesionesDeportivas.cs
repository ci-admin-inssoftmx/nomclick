using com.inssoftmx.Entity;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatLesionesDeportivas 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int InsertLesionDeportiva(EntLesionesDeportivas EntLesion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int Regreso = 0;
                Query.Append(" INSERT INTO dbo.tb_LesionesDeportivas ( PadeceLesion ,DescripcionCual ,DescripcionSecuelas ,IdEmpleado ,Fecha) " +
                             "VALUES  ( " + EntLesion.PadeceLesion + " ,'" + EntLesion.DescripcionLesion + "' , '" + EntLesion.Secuelas + "' , " + EntLesion.IdEmpleado + " , '" + EntLesion.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                Regreso = com.ExecuteNonQuery();

                    return Regreso;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateLesionDeportiva(EntLesionesDeportivas EntLesion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            int Regreso = 0;
                Query.Append(" update dbo.tb_LesionesDeportivas set  PadeceLesion= " + EntLesion.PadeceLesion + " ,DescripcionCual='" + EntLesion.DescripcionLesion + "' ,DescripcionSecuelas='" + EntLesion.Secuelas + "' " +
                            " where IdEmpleado= " + EntLesion.IdEmpleado + "and Fecha='" + EntLesion.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                Regreso = com.ExecuteNonQuery();

                    return Regreso;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntLesionesDeportivas LesionesDeportivas(EntLesionesDeportivas EntLesiones)
        {
            try {
                DataTable dt = new DataTable();
            dt = TbLesionesDeportivas(EntLesiones);
            EntLesionesDeportivas EntLesion = new EntLesionesDeportivas();
            foreach (DataRow dr in dt.Rows)
            {

                EntLesion.IdLesionDeportiva = Convert.ToInt32(dr["IdCatIncapacidad"]);
                EntLesion.PadeceLesion = Convert.ToInt32(dr["IdCatIncapacidad"]);
                EntLesion.DescripcionLesion = dr["DescCatIncapacidad"].ToString();
                EntLesion.Secuelas = dr["DescCatIncapacidad"].ToString();
                EntLesion.IdEmpleado = Convert.ToInt32(dr["DescCatIncapacidad"].ToString());
            }
            return EntLesion;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable TbLesionesDeportivas(EntLesionesDeportivas EntLesiones)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();

            Query.Append("select IdCatIncapacidad,DescCatIncapacidad from tb_CatIncapacidades");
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

        public EntLesionesDeportivas EntLesionesDeportivasEmpleado(int IdEmpleado, string Fecha)
        {
            try {
                DataTable dt = new DataTable();
                dt = TbEntLesionesDeportivasEmpleado(IdEmpleado, Fecha);
            EntLesionesDeportivas EntLesion = new EntLesionesDeportivas();
            foreach (DataRow dr in dt.Rows)
            {

                EntLesion.IdLesionDeportiva = Convert.ToInt32(dr["IdLesionesDeportivas"]);
                EntLesion.PadeceLesion = Convert.ToInt32(dr["PadeceLesion"]);
                EntLesion.DescripcionLesion = dr["DescripcionCual"].ToString();
                EntLesion.Secuelas = dr["DescripcionSecuelas"].ToString();
                EntLesion.IdEmpleado = Convert.ToInt32(IdEmpleado);
            }
            return EntLesion;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable TbEntLesionesDeportivasEmpleado(int IdEmpleado, string Fecha)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();

                    Query.Append("SELECT IdLesionesDeportivas,PadeceLesion,DescripcionCual,DescripcionSecuelas FROM dbo.tb_LesionesDeportivas WHERE IdEmpleado = " + IdEmpleado + " AND fecha = '" + Fecha + "'");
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
    }
}
