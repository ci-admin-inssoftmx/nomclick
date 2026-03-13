using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatPiramideOrganizacional 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerNivelEmpresa(int IdEmpresa,int IndicePadre)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdNivel,DescNivel,IdNivelPadre FROM dbo.tb_NivelesEmpresa WHERE IdEmpresa= " + IdEmpresa + " AND Estatus= 1 AND IdNivelPadre = " + IndicePadre + "");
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


        public DataTable ObtenerCatNivelEmpresa( int IndicePadre)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatNivel, DescCatNivel,IdNivel,IdCatNivelPadre FROM tb_CatNivelesEmpresa WHERE IdNivel = " + IndicePadre + " AND Estatus = 1");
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

        public DataTable ObtenerCatNivelRelacionEmpresa(int IndicePadre)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatNivel, DescCatNivel,IdNivel,IdCatNivelPadre FROM tb_CatNivelesEmpresa WHERE IdNivel = " + IndicePadre + "");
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

        public int InsertaNivelEmpresa(EntNivelesEmpresa entNivelesEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT dbo.tb_NivelesEmpresa ( DescNivel ,IdNivelPadre ,IdEmpresa ,Estatus)");
                    Query.Append("VALUES  ( '" + entNivelesEmpresa.DescNivel + "' , " + entNivelesEmpresa.IdNivelPadre + " , " + entNivelesEmpresa.Empresa.IdEmpresa + " , " + entNivelesEmpresa.Estatus + " )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;

                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int InsertaCatNivelEmpresa(EntCatNivelesEmpresa entCatNivelesEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO  dbo.tb_CatNivelesEmpresa ( DescCatNivel ,IdNivel ,IdCatNivelPadre ,Estatus) ");
                    Query.Append("VALUES  ( '" + entCatNivelesEmpresa.DescCatNivel + "' , " + entCatNivelesEmpresa.NivelEmpresa.IdNivel + ", " + entCatNivelesEmpresa.IdCatNivelPadre + " ,  " + entCatNivelesEmpresa.Estatus + " )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int ActualizaCatNivelEmpresa(EntCatNivelesEmpresa entCatNivelesEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_CatNivelesEmpresa SET DescCatNivel = '" + entCatNivelesEmpresa.DescCatNivel + "', IdCatNivelPadre = " + entCatNivelesEmpresa.IdCatNivelPadre + ",  Estatus = " + entCatNivelesEmpresa.Estatus + " WHERE IdCatNivel = " + entCatNivelesEmpresa.IdCatNivel + "");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminaCatNivelEmpresa(int IdCatNivel)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_CatNivelesEmpresa SET   Estatus = 0 WHERE IdCatNivel = " + IdCatNivel + "");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerNivelesEmpresaPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdNivel, DescNivel " +
                                    "FROM dbo.tb_NivelesEmpresa " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresa = " + IdEmpresa + " " +
                                    "ORDER BY IdNivelPadre ASC");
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

        public List<EntNivelesEmpresa> GetNivelesEmpresaPorEmpresa(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerNivelesEmpresaPorEmpresa(IdEmpresa);
                List<EntNivelesEmpresa> LstNivelesEmpresa = new List<EntNivelesEmpresa>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntNivelesEmpresa NivelesEmpresa = new EntNivelesEmpresa();
                    NivelesEmpresa.IdNivel = Convert.ToInt32(dr["IdNivel"]);
                    NivelesEmpresa.DescNivel = dr["DescNivel"].ToString();
                    LstNivelesEmpresa.Add(NivelesEmpresa);
                }
                return LstNivelesEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerCatalogoNivelesPorNivel(int IdNivel)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatNivel, DescCatNivel " +
                                    "FROM dbo.tb_CatNivelesEmpresa " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdNivel = " + IdNivel);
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

        public List<EntCatNivelesEmpresa> GetCatalogoNivelesporNivel(int IdNivel)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerCatalogoNivelesPorNivel(IdNivel);
                List<EntCatNivelesEmpresa> LstCatNivelesEmpresa = new List<EntCatNivelesEmpresa>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatNivelesEmpresa CatNivelesEmpresa = new EntCatNivelesEmpresa();
                    CatNivelesEmpresa.IdCatNivel = Convert.ToInt32(dr["IdCatNivel"]);
                    CatNivelesEmpresa.DescCatNivel = dr["DescCatNivel"].ToString();
                    LstCatNivelesEmpresa.Add(CatNivelesEmpresa);
                }
                return LstCatNivelesEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable ObtenerIdNivelPadre(int IdNivel)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdNivelPadre FROM dbo.tb_NivelesEmpresa WHERE IdNivel = " + IdNivel + "");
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