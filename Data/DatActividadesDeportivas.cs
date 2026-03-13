using System;
using System.Collections.Generic;
using System.Text;
using com.inssoftmx.Entity;
using System.Data.SqlClient;
using System.Data;

namespace com.inssoftmx.Data
{
    public class DatActividadesDeportivas 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AltaActiviadesDeportivas(EntActividadesDeportivas ActividadesDeportivas)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    SqlCommand com = new SqlCommand("Spr_InsertActividadDeportiva", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@NombreActividadDeportiva", ActividadesDeportivas.NombreActividadDeportiva);
                    com.Parameters.AddWithValue("@DescActividadDeportiva", ActividadesDeportivas.DescActividadDeportiva);
                    com.Parameters.AddWithValue("@IdTipoActivdiadDeportiva", ActividadesDeportivas.ActividadDeportiva.IdTipoActividadDeportiva);
                    com.Parameters.AddWithValue("@Estatus", int.Parse(ActividadesDeportivas.Estatus));
                    com.Parameters.AddWithValue("@Fotografia", ActividadesDeportivas.Fotografia);
                    com.Parameters.AddWithValue("@DescImagen", ActividadesDeportivas.DescImagen);
                    com.Parameters.AddWithValue("@IdEmpresa", ActividadesDeportivas.Empresa.IdEmpresa);
                    com.Parameters.AddWithValue("@Borrado", ActividadesDeportivas.Borrado);

                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }            
        }

        private DataTable LlenarActividadesDeportivas(int IdTipoActivdiadDeportiva, int IdEmpresa)
        {          
            try
            {
                StringBuilder Query = new StringBuilder();
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"SELECT ActDep.IdActividadDeportiva, ActDep.NombreActividadDeportiva, ActDep.DescActividadDeportiva, ActDep.IdTipoActividadDeportiva,
                                TipAct.DescActividadDeportiva as TipoActividad,CASE ActDep.Estatus WHEN 1 THEN 'Activo' ELSE 'Inactivo' END AS Estatus,
                                ActDep.Fotografia, ActDep.DescImagen
                                FROM tb_ActividadesDeportivas ActDep 
                                INNER JOIN tb_CatTipoActividadDeportiva TipAct ON ActDep.IdTipoActividadDeportiva = 
                                TipAct.IdTipoActividadDeportiva where TipAct.IdTipoActividadDeportiva =" + IdTipoActivdiadDeportiva + " and ActDep.IdEmpresa =" + IdEmpresa + " and ActDep.Borrado = 1"
                                + " ORDER BY Estatus, ActDep.IdActividadDeportiva DESC");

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


        private DataTable LlenarActividadesDeportivasActivas(int IdTipoActivdiadDeportiva, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT ActDep.IdActividadDeportiva, ActDep.NombreActividadDeportiva, ActDep.DescActividadDeportiva, ActDep.IdTipoActividadDeportiva,
                                TipAct.DescActividadDeportiva as TipoActividad,CASE ActDep.Estatus WHEN 1 THEN 'Activo' ELSE 'Inactivo' END AS Estatus,
                                ActDep.Fotografia, ActDep.DescImagen
                                FROM tb_ActividadesDeportivas ActDep 
                                INNER JOIN tb_CatTipoActividadDeportiva TipAct ON ActDep.IdTipoActividadDeportiva = 
                                TipAct.IdTipoActividadDeportiva where TipAct.IdTipoActividadDeportiva =" + IdTipoActivdiadDeportiva + " and ActDep.IdEmpresa =" + IdEmpresa + " and ActDep.Borrado = 1 and Estatus = 1"
                                + " ORDER BY Estatus, ActDep.IdActividadDeportiva DESC");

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

        public List<EntActividadesDeportivas> ListActividadesDeportivasActivas(int IdTipoActivdiadDeportiva, int IdEmpresa)
        {
            try
            {
                List<EntActividadesDeportivas> ActividadesDeportivas = new List<EntActividadesDeportivas>();
                DataTable dt = new DataTable();
                dt = LlenarActividadesDeportivasActivas(IdTipoActivdiadDeportiva, IdEmpresa);

                foreach (DataRow dr in dt.Rows)
                {
                    EntActividadesDeportivas ActividadDeportiva = new EntActividadesDeportivas();
                    ActividadDeportiva.ActividadDeportiva = new EntCatTipoActividadDeportiva();

                    ActividadDeportiva.IdActividadDeportiva = Convert.ToInt32(dr["IdActividadDeportiva"]);
                    ActividadDeportiva.NombreActividadDeportiva = dr["NombreActividadDeportiva"].ToString();
                    ActividadDeportiva.DescActividadDeportiva = dr["DescActividadDeportiva"].ToString();
                    ActividadDeportiva.ActividadDeportiva.IdTipoActividadDeportiva = Convert.ToInt32(dr["IdTipoActividadDeportiva"]);
                    ActividadDeportiva.ActividadDeportiva.DescActividadDeportiva = dr["TipoActividad"].ToString();
                    ActividadDeportiva.Estatus = dr["Estatus"].ToString();
                    ActividadDeportiva.Fotografia = (byte[])dr["Fotografia"];
                    ActividadDeportiva.FotografiaString = Convert.ToBase64String(ActividadDeportiva.Fotografia);
                    ActividadDeportiva.DescImagen = dr["DescImagen"].ToString();

                    ActividadesDeportivas.Add(ActividadDeportiva);
                }

                return ActividadesDeportivas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntActividadesDeportivas> ListActividadesDeportivas(int IdTipoActivdiadDeportiva,int IdEmpresa)
        {
            try
            {
                List<EntActividadesDeportivas> ActividadesDeportivas = new List<EntActividadesDeportivas>();
                DataTable dt = new DataTable();
                dt = LlenarActividadesDeportivas(IdTipoActivdiadDeportiva, IdEmpresa);

                foreach (DataRow dr in dt.Rows)
                {
                    EntActividadesDeportivas ActividadDeportiva = new EntActividadesDeportivas();
                    ActividadDeportiva.ActividadDeportiva = new EntCatTipoActividadDeportiva();

                    ActividadDeportiva.IdActividadDeportiva = Convert.ToInt32(dr["IdActividadDeportiva"]);
                    ActividadDeportiva.NombreActividadDeportiva = dr["NombreActividadDeportiva"].ToString();
                    ActividadDeportiva.DescActividadDeportiva = dr["DescActividadDeportiva"].ToString();
                    ActividadDeportiva.ActividadDeportiva.IdTipoActividadDeportiva = Convert.ToInt32(dr["IdTipoActividadDeportiva"]);
                    ActividadDeportiva.ActividadDeportiva.DescActividadDeportiva = dr["TipoActividad"].ToString();
                    ActividadDeportiva.Estatus = dr["Estatus"].ToString();
                    ActividadDeportiva.Fotografia = (byte[])dr["Fotografia"];
                    ActividadDeportiva.DescImagen = dr["DescImagen"].ToString();

                    ActividadesDeportivas.Add(ActividadDeportiva);
                }

                return ActividadesDeportivas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable LlenarActividadDeportivaPorId(int IdActividadDeportiva)
        {
            try
            {
                StringBuilder Query = new StringBuilder();
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"SELECT ActDep.IdActividadDeportiva, ActDep.NombreActividadDeportiva, ActDep.DescActividadDeportiva, ActDep.IdTipoActividadDeportiva,
                                TipAct.DescActividadDeportiva as TipoActividad,CASE ActDep.Estatus WHEN 1 THEN 'Activo' ELSE 'Inactivo' END AS Estatus,
                                ActDep.Fotografia, ActDep.DescImagen
                                FROM tb_ActividadesDeportivas ActDep 
                                INNER JOIN tb_CatTipoActividadDeportiva TipAct ON ActDep.IdTipoActividadDeportiva = 
                                TipAct.IdTipoActividadDeportiva where IdActividadDeportiva
                                 =" + IdActividadDeportiva + " and ActDep.Borrado = 1");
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

        public EntActividadesDeportivas GetActividadesDeportivasPorId(int IdActividadDeportiva)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = LlenarActividadDeportivaPorId(IdActividadDeportiva);
                EntActividadesDeportivas ActividadDeportiva = new EntActividadesDeportivas();
                ActividadDeportiva.ActividadDeportiva = new EntCatTipoActividadDeportiva();

                foreach (DataRow dr in dt.Rows)
                {
                    ActividadDeportiva.IdActividadDeportiva = Convert.ToInt32(dr["IdActividadDeportiva"]);
                    ActividadDeportiva.NombreActividadDeportiva = dr["NombreActividadDeportiva"].ToString();
                    ActividadDeportiva.DescActividadDeportiva = dr["DescActividadDeportiva"].ToString();
                    ActividadDeportiva.ActividadDeportiva.IdTipoActividadDeportiva = Convert.ToInt32(dr["IdTipoActividadDeportiva"]);
                    ActividadDeportiva.ActividadDeportiva.DescActividadDeportiva = dr["TipoActividad"].ToString();
                    ActividadDeportiva.Estatus = dr["Estatus"].ToString();
                    ActividadDeportiva.Fotografia = (byte[])dr["Fotografia"];
                    ActividadDeportiva.FotografiaString = Convert.ToBase64String((ActividadDeportiva.Fotografia != null ? ActividadDeportiva.Fotografia : null));
                    ActividadDeportiva.DescImagen = dr["DescImagen"].ToString();
                }

                return ActividadDeportiva;
            }
            catch (Exception ex) {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private int BajaActividadesDeportivasDat(int IdActividadDeportiva)
        {          
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"UPDATE tb_ActividadesDeportivas SET Borrado = 0 WHERE IdActividadDeportiva =" + IdActividadDeportiva);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }            
        }

        public int BajaActividadesDeportivas(int IdActividadDeportiva)
        {
            try {
                int LineasAfectadas = BajaActividadesDeportivasDat(IdActividadDeportiva);
                return LineasAfectadas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ModificacionActividadDeportivaDat(EntActividadesDeportivas ActividadDeportiva)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    SqlCommand com = new SqlCommand("Spr_UpdateActividadDeportiva", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@NombreActividadDeportiva", ActividadDeportiva.NombreActividadDeportiva);
                    com.Parameters.AddWithValue("@DescActividadDeportiva", ActividadDeportiva.DescActividadDeportiva);
                    com.Parameters.AddWithValue("@IdTipoActivdiadDeportiva", ActividadDeportiva.ActividadDeportiva.IdTipoActividadDeportiva);
                    com.Parameters.AddWithValue("@Estatus", int.Parse(ActividadDeportiva.Estatus));
                    com.Parameters.AddWithValue("@Fotografia", ActividadDeportiva.Fotografia);
                    com.Parameters.AddWithValue("@DescImagen", ActividadDeportiva.DescImagen);
                    com.Parameters.AddWithValue("@IdActividadDeportiva", ActividadDeportiva.IdActividadDeportiva);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int ModificacionActividadDeportiva(EntActividadesDeportivas ActividadDeportiva)
        {
            try {
                int LineasAfectadas = 0;
                LineasAfectadas = ModificacionActividadDeportivaDat(ActividadDeportiva);

                return LineasAfectadas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private DataTable LlenarEntActividadesDeportivas(int IdActividaDeportiva)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Fotografia from tb_ActividadesDeportivas where IdActividadDeportiva =" + IdActividaDeportiva);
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

        public byte[] GetActividadesDeportivasImg(int IdActividaDeportiva)
        {
            try {
                EntActividadesDeportivas ActividadesDeportivas = new EntActividadesDeportivas();
                DataTable dt = new DataTable();
                dt = LlenarEntActividadesDeportivas(IdActividaDeportiva);

                foreach (DataRow dr in dt.Rows)
                {
                    ActividadesDeportivas.Fotografia = (byte[])dr["Fotografia"];
                }

                return ActividadesDeportivas.Fotografia;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}