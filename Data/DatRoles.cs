using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatRoles 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public List<EntRoles> GetListRolesActivosPorEmpresa(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerRolesActivosPorEmpresa(IdEmpresa);
                List<EntRoles> LstRoles = new List<EntRoles>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRoles Rol = new EntRoles();
                    Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    Rol.DescRol = dr["DescRol"].ToString();
                    LstRoles.Add(Rol);
                }
                return LstRoles;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRolesActivosPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdRol, DescRol " +
                                    "FROM dbo.tb_Roles " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresa = " + IdEmpresa);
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

        public List<EntRoles> GetListRolesActivosPorNombre(int IdEmpresa, string DescRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerRolesActivosPorNombre(IdEmpresa, DescRol);
                List<EntRoles> LstRoles = new List<EntRoles>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRoles Rol = new EntRoles();
                    Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    Rol.DescRol = dr["DescRol"].ToString();
                    LstRoles.Add(Rol);
                }
                return LstRoles;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRolesActivosPorNombre(int IdEmpresa, string DescRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdRol, DescRol " +
                                    "FROM dbo.tb_Roles " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresa = " + IdEmpresa + " " +
                                    "AND DescRol LIKE '%" + DescRol + "%'");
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

        public List<EntRoles> GetListRolesPorNombre(int IdEmpresa, string DescRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerRolesPorNombre(IdEmpresa, DescRol);
                List<EntRoles> LstRoles = new List<EntRoles>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRoles Rol = new EntRoles();
                    Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    Rol.DescRol = dr["DescRol"].ToString();
                    LstRoles.Add(Rol);
                }
                return LstRoles;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRolesPorNombre(int IdEmpresa, string DescRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdRol, DescRol " +
                                    "FROM dbo.tb_Roles " +
                                    "WHERE IdEmpresa = " + IdEmpresa + " " +
                                    "AND DescRol LIKE '%" + DescRol + "%'");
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

        public int EliminarRol(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_Roles " +
                                    "SET Estatus = 0 " +
                                    "WHERE IdRol = " + IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int LineasAfectadas = 0;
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

        public List<EntRoles> GetListRolesPorEmpresa(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerRolesPorEmpresa(IdEmpresa);
                List<EntRoles> LstRoles = new List<EntRoles>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRoles Rol = new EntRoles();
                    Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    Rol.DescRol = dr["DescRol"].ToString();
                    LstRoles.Add(Rol);
                }
                return LstRoles;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRolesPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdRol, DescRol " +
                                    "FROM dbo.tb_Roles " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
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

        public EntRoles GetRolPorId(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerRolPorId(IdEmpresa);
                EntRoles Rol = new EntRoles();
                foreach (DataRow dr in dt.Rows)
                {
                    Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    Rol.DescRol = dr["DescRol"].ToString();
                    Rol.Empresa = new EntEmpresas();
                    Rol.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Rol.Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Rol.Estatus = Convert.ToInt32(dr["Estatus"]);
                }
                return Rol;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRolPorId(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Rol.IdRol, Rol.DescRol, Empresa.IdEmpresa, Empresa.DescEmpresa, Rol.Estatus " +
                                    "FROM dbo.tb_Roles Rol " +
                                    "INNER JOIN dbo.tb_Empresas Empresa " +
                                    "ON Empresa.IdEmpresa = Rol.IdEmpresa " +
                                    "WHERE Rol.IdRol = " + IdRol);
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