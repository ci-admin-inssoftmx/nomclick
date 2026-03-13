using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatAccesos 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public List<EntAccesoModulosRol> GetListModulosMenu(int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerModulosMenu(IdRol);
                List<EntAccesoModulosRol> LstAccesoModulosRol = new List<EntAccesoModulosRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoModulosRol accesoModulosRol = new EntAccesoModulosRol();
                    accesoModulosRol.IdAccesoModuloRol = Convert.ToInt32(dr["IdAccesoModuloRol"]);
                    accesoModulosRol.Modulo = new EntModulos();
                    accesoModulosRol.Modulo.IdModulo = Convert.ToInt32(dr["IdModulo"]);
                    accesoModulosRol.Modulo.DescModulo = dr["DescModulo"].ToString();
                    accesoModulosRol.AccesoModulo = Convert.ToBoolean(dr["AccesoModulo"]);
                    accesoModulosRol.Rol = new EntRoles();
                    accesoModulosRol.Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    accesoModulosRol.Rol.DescRol = dr["DescRol"].ToString();
                    LstAccesoModulosRol.Add(accesoModulosRol);
                }
                return LstAccesoModulosRol;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerModulosMenu(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AccesoModulosRol.IdAccesoModuloRol, Modulos.IdModulo, Modulos.DescModulo, AccesoModulosRol.AccesoModulo, " +
                        "Roles.IdRol, Roles.DescRol " +
                        "FROM tb_AccesoModulosRol AccesoModulosRol " +
                        "INNER JOIN dbo.tb_Modulos Modulos " +
                        "ON AccesoModulosRol.IdModulo = Modulos.IdModulo " +
                        "INNER JOIN tb_Roles Roles " +
                        "ON AccesoModulosRol.IdRol = Roles.IdRol " +
                        "WHERE Modulos.Estatus = 1 " +
                        "AND AccesoModulosRol.AccesoModulo = 1 " +
                        "AND AccesoModulosRol.IdRol = " + IdRol+
                        " ORDER BY Modulos.IdModulo");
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

        public int GetIdModulo(string NombreModulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdModulo FROM dbo.tb_Modulos " +
                        "WHERE DescModulo = '" + NombreModulo + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdModulo = 0;
                    connection.Open();
                    IdModulo = Convert.ToInt32(com.ExecuteScalar());

                    return IdModulo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public string GetNombreModuloPorId(int IdModulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT DescModulo " +
                                    "FROM dbo.tb_Modulos " +
                                    "WHERE IdModulo = " + IdModulo);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string NombreModulo = string.Empty;
                    connection.Open();
                    NombreModulo = com.ExecuteScalar().ToString();

                    return NombreModulo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int GetIdSubModulo(string NombreSubModulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdSubModulo FROM dbo.tb_SubModulos " +
                        "WHERE DescSubModulo = '" + NombreSubModulo + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdModulo = 0;
                    connection.Open();
                    IdModulo = Convert.ToInt32(com.ExecuteScalar());

                    return IdModulo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int GetIdModuloPorIdSubModulo(int IdSubModulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdModulo " +
                                    "FROM tb_SubModulos " +
                                    "WHERE IdSubModulo = " + IdSubModulo);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdModulo = 0;
                    connection.Open();
                    IdModulo = Convert.ToInt32(com.ExecuteScalar());

                    return IdModulo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoSubModulosRol> GetListAccesoSubModulos(int IdModulo, int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerAccesoSubModulos(IdModulo, IdRol);
                List<EntAccesoSubModulosRol> LstAccesoSubModulos = new List<EntAccesoSubModulosRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoSubModulosRol AccesoSubModuloRol = new EntAccesoSubModulosRol();
                    AccesoSubModuloRol.IdAccesoSubModuloRol = Convert.ToInt32(dr["IdAccesoSubModuloRol"]);
                    AccesoSubModuloRol.SubModulo = new EntSubModulos();
                    AccesoSubModuloRol.SubModulo.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    AccesoSubModuloRol.SubModulo.DescSubModulo = dr["DescSubModulo"].ToString();
                    AccesoSubModuloRol.SubModulo.URL = dr["URL"].ToString();
                    AccesoSubModuloRol.SubModulo.Modulo = new EntModulos();
                    AccesoSubModuloRol.SubModulo.Modulo.DescModulo = dr["DescModulo"].ToString();
                    AccesoSubModuloRol.AccesoSubModulo = Convert.ToBoolean(dr["AccesoSubModulo"]);
                    LstAccesoSubModulos.Add(AccesoSubModuloRol);
                }
                return LstAccesoSubModulos;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerAccesoSubModulos(int IdModulo, int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AccesoSubModulosRol.IdAccesoSubModuloRol, SubModulos.IdSubModulo, SubModulos.DescSubModulo, SubModulos.URL, Modulo.DescModulo," +
                        "AccesoSubModulosRol.AccesoSubModulo " +
                        "FROM tb_AccesoSubModulosRol AccesoSubModulosRol " +
                        "INNER JOIN dbo.tb_SubModulos SubModulos " +
                        "ON AccesoSubModulosRol.IdSubModulo = SubModulos.IdSubModulo " +
                        "INNER JOIN dbo.tb_Modulos Modulo " +
                        "ON Modulo.IdModulo = SubModulos.IdModulo " +
                        "WHERE SubModulos.IdModulo = " + IdModulo + " " +
                        "AND SubModulos.Estatus = 1 " +
                        "AND AccesoSubModulosRol.AccesoSubModulo = 1 " +
                        "AND AccesoSubModulosRol.IdRol = " + IdRol + " " +
                        "ORDER BY SubModulos.IdSubModulo");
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

        public string ObtenerUrlSubModulo(int IdSubModulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT URL " +
                        "FROM dbo.tb_SubModulos " +
                        "WHERE IdSubModulo = " + IdSubModulo);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    string URL = com.ExecuteScalar().ToString();

                    return URL;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoOperacionesRol> GetListAccesoOperaciones(int IdSubModulo, int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerAccesoOperaciones(IdSubModulo, IdRol);
                List<EntAccesoOperacionesRol> LstAccesoOperaciones = new List<EntAccesoOperacionesRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoOperacionesRol AccesoOperacionesRol = new EntAccesoOperacionesRol();
                    AccesoOperacionesRol.IdAccesoOperacionesRol = Convert.ToInt32(dr["IdOperacionesRol"]);
                    AccesoOperacionesRol.SubModulo = new EntSubModulos();
                    AccesoOperacionesRol.SubModulo.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    AccesoOperacionesRol.SubModulo.DescSubModulo = dr["DescSubModulo"].ToString();
                    AccesoOperacionesRol.SubModulo.URL = dr["URL"].ToString();
                    AccesoOperacionesRol.Alta = Convert.ToBoolean(dr["Alta"]);
                    AccesoOperacionesRol.Baja = Convert.ToBoolean(dr["Baja"]);
                    AccesoOperacionesRol.Consulta = Convert.ToBoolean(dr["Consulta"]);
                    AccesoOperacionesRol.Modificacion = Convert.ToBoolean(dr["Modificacion"]);
                    AccesoOperacionesRol.Envio = Convert.ToBoolean(dr["Envio"]);
                    AccesoOperacionesRol.Seguimiento = Convert.ToBoolean(dr["Seguimiento"]);
                    AccesoOperacionesRol.Diagnostico = Convert.ToBoolean(dr["Diagnostico"]);
                    AccesoOperacionesRol.Cuestionario = Convert.ToBoolean(dr["Cuestionario"]);
                    AccesoOperacionesRol.Herramienta = Convert.ToBoolean(dr["Herramienta"]);
                    AccesoOperacionesRol.NOM035 = Convert.ToBoolean(dr["NOM035"]);
                    AccesoOperacionesRol.PreguntasFrecuentes = Convert.ToBoolean(dr["PreguntasFrecuentes"]);
                    LstAccesoOperaciones.Add(AccesoOperacionesRol);
                }
                return LstAccesoOperaciones;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerAccesoOperaciones(int IdSubModulo, int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AccesoOperacionesRol.IdOperacionesRol, SubModulos.IdSubModulo, SubModulos.DescSubModulo, SubModulos.URL, AccesoOperacionesRol.Alta, " +
                        "AccesoOperacionesRol.Baja, AccesoOperacionesRol.Consulta, AccesoOperacionesRol.Modificacion, " +
                        "AccesoOperacionesRol.Envio, AccesoOperacionesRol.Seguimiento, AccesoOperacionesRol.Diagnostico, " +
                        "AccesoOperacionesRol.Cuestionario, AccesoOperacionesRol.Herramienta, AccesoOperacionesRol.NOM035, AccesoOperacionesRol.PreguntasFrecuentes " +
                        "FROM tb_AccesoOperacionesRol AccesoOperacionesRol " +
                        "INNER JOIN dbo.tb_SubModulos SubModulos " +
                        "ON AccesoOperacionesRol.IdSubModulo = SubModulos.IdSubModulo " +
                        "WHERE SubModulos.IdSubModulo = " + IdSubModulo + " " +
                        "AND AccesoOperacionesRol.IdRol = " + IdRol);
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

        public List<EntAccesoOperacionesEmpresa> GetPrivilegiosPorEmpresa(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegiosPorEmpresa(IdEmpresa);
                List<EntAccesoOperacionesEmpresa> LstAccesoOperacionesEmpresa = new List<EntAccesoOperacionesEmpresa>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoOperacionesEmpresa AccesoOperacionesEmpresa = new EntAccesoOperacionesEmpresa();
                    AccesoOperacionesEmpresa.SubModulo = new EntSubModulos();
                    AccesoOperacionesEmpresa.SubModulo.Modulo = new EntModulos();
                    AccesoOperacionesEmpresa.SubModulo.Modulo.IdModulo = Convert.ToInt32(dr["IdModulo"]);
                    AccesoOperacionesEmpresa.SubModulo.Modulo.DescModulo = dr["DescModulo"].ToString();
                    AccesoOperacionesEmpresa.SubModulo.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    AccesoOperacionesEmpresa.SubModulo.DescSubModulo = dr["DescSubModulo"].ToString();
                    AccesoOperacionesEmpresa.Alta = Convert.ToBoolean(dr["Alta"]);
                    AccesoOperacionesEmpresa.Baja = Convert.ToBoolean(dr["Baja"]);
                    AccesoOperacionesEmpresa.Consulta = Convert.ToBoolean(dr["Consulta"]);
                    AccesoOperacionesEmpresa.Modificacion = Convert.ToBoolean(dr["Modificacion"]);
                    AccesoOperacionesEmpresa.Envio = Convert.ToBoolean(dr["Envio"]);
                    AccesoOperacionesEmpresa.Seguimiento = Convert.ToBoolean(dr["Seguimiento"]);
                    AccesoOperacionesEmpresa.Diagnostico = Convert.ToBoolean(dr["Diagnostico"]);
                    AccesoOperacionesEmpresa.Cuestionario = Convert.ToBoolean(dr["Cuestionario"]);
                    LstAccesoOperacionesEmpresa.Add(AccesoOperacionesEmpresa);
                }
                return LstAccesoOperacionesEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerPrivilegiosPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Modulo.IdModulo, Modulo.DescModulo, SubModulo.IdSubModulo, SubModulo.DescSubModulo, AccesoOperaciones.Alta, AccesoOperaciones.Baja, " +
                                    "AccesoOperaciones.Consulta, AccesoOperaciones.Modificacion, " +
                                    "AccesoOperaciones.Envio, AccesoOperaciones.Seguimiento,  AccesoOperaciones.Diagnostico, " +
                                    "AccesoOperaciones.Cuestionario " +
                                    "FROM dbo.tb_AccesoOperacionesEmpresa AccesoOperaciones " +
                                    "INNER JOIN dbo.tb_SubModulos SubModulo " +
                                    "ON SubModulo.IdSubModulo = AccesoOperaciones.IdSubModulo " +
                                    "INNER JOIN dbo.tb_AccesoSubModulosEmpresa AccesoSubModulo " +
                                    "ON AccesoSubModulo.IdSubModulo = SubModulo.IdSubModulo " +
                                    "INNER JOIN dbo.tb_AccesoModulosEmpresa AccesoModulo " +
                                    "ON AccesoModulo.IdModulo = SubModulo.IdModulo " +
                                    "INNER JOIN dbo.tb_Modulos Modulo " +
                                    "ON Modulo.IdModulo = AccesoModulo.IdModulo " +
                                    "WHERE Modulo.Estatus = 1 " +
                                    "AND SubModulo.Estatus = 1 " +
                                    "AND AccesoModulo.AccesoModulo = 1 " +
                                    "AND AccesoSubModulo.AccesoSubModulo = 1 " +
                                    "AND AccesoModulo.IdEmpresa = " + IdEmpresa + " " +
                                    "AND AccesoSubModulo.IdEmpresa = " + IdEmpresa + " " +
                                    "AND AccesoOperaciones.IdEmpresa = " + IdEmpresa + " " +
                                    "ORDER BY Modulo.DescModulo");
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

        public int AgregarAccesosModulosPorRol(List<EntAccesoModulosRol> LstAccesoModulosRol, int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntAccesoModulosRol AccesoModulosRol in LstAccesoModulosRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("INSERT INTO dbo.tb_AccesoModulosRol " +
                                        "(IdModulo, AccesoModulo, IdRol) " +
                                        "VALUES(" + AccesoModulosRol.Modulo.IdModulo + ", " +
                                        Convert.ToInt32(AccesoModulosRol.AccesoModulo) + ", " +
                                        IdRol + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int AgregarAccesosSubModulosPorRol(List<EntAccesoSubModulosRol> LstAccesoSubModulosRol, int IdRol)
        {           
            try {
                int LineasAfectadas = 0;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    foreach (EntAccesoSubModulosRol AccesoSubModulosRol in LstAccesoSubModulosRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("INSERT INTO dbo.tb_AccesoSubModulosRol " +
                                        "(IdSubModulo, AccesoSubModulo, IdRol) " +
                                        "VALUES(" + AccesoSubModulosRol.SubModulo.IdSubModulo + ", " +
                                        Convert.ToInt32(AccesoSubModulosRol.AccesoSubModulo) + ", " +
                                        IdRol + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int AgregarAccesosOperacionesPorRol(List<EntAccesoOperacionesRol> LstAccesoOperacionesRol, int IdRol)
        {          
            try
            {
                int LineasAfectadas = 0;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    foreach (EntAccesoOperacionesRol AccesoOperacionesRol in LstAccesoOperacionesRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("INSERT INTO dbo.tb_AccesoOperacionesRol " +
                                        "(IdSubModulo, Alta, Baja, Consulta, Modificacion, IdRol) " +
                                        "VALUES(" + AccesoOperacionesRol.SubModulo.IdSubModulo + ", " +
                                        Convert.ToInt32(AccesoOperacionesRol.Alta) + ", " +
                                        Convert.ToInt32(AccesoOperacionesRol.Baja) + ", " +
                                        Convert.ToInt32(AccesoOperacionesRol.Consulta) + ", " +
                                        Convert.ToInt32(AccesoOperacionesRol.Modificacion) + ", " +
                                        IdRol + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public bool VerificarRolExistente(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT 1 " +
                                    "FROM tb_Roles " +
                                    "WHERE DescRol = '" + Rol.DescRol + "' " +
                                    "AND IdEmpresa = " + Rol.Empresa.IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    bool Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int AgregarRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertRol", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@DescRol", Rol.DescRol);
                    com.Parameters.AddWithValue("@IdEmpresa", Rol.Empresa.IdEmpresa);
                    int IdRol = 0;
                    connection.Open();
                    IdRol = Convert.ToInt32(com.ExecuteScalar());

                    return IdRol;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntAccesoOperacionesRol> GetPrivilegiosPorRol(int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegiosPorRol(IdRol);
                List<EntAccesoOperacionesRol> LstAccesoOperacionesEmpresa = new List<EntAccesoOperacionesRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoOperacionesRol AccesoOperacionesRol = new EntAccesoOperacionesRol();
                    AccesoOperacionesRol.SubModulo = new EntSubModulos();
                    AccesoOperacionesRol.SubModulo.Modulo = new EntModulos();
                    AccesoOperacionesRol.SubModulo.Modulo.IdModulo = Convert.ToInt32(dr["IdModulo"]);
                    AccesoOperacionesRol.SubModulo.Modulo.DescModulo = dr["DescModulo"].ToString();
                    AccesoOperacionesRol.SubModulo.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    AccesoOperacionesRol.SubModulo.DescSubModulo = dr["DescSubModulo"].ToString();
                    AccesoOperacionesRol.Alta = Convert.ToBoolean(dr["Alta"]);
                    AccesoOperacionesRol.Baja = Convert.ToBoolean(dr["Baja"]);
                    AccesoOperacionesRol.Consulta = Convert.ToBoolean(dr["Consulta"]);
                    AccesoOperacionesRol.Modificacion = Convert.ToBoolean(dr["Modificacion"]);
                    AccesoOperacionesRol.Envio = Convert.ToBoolean(dr["Envio"]);
                    AccesoOperacionesRol.Seguimiento = Convert.ToBoolean(dr["Seguimiento"]);
                    AccesoOperacionesRol.Diagnostico = Convert.ToBoolean(dr["Diagnostico"]);
                    AccesoOperacionesRol.Cuestionario = Convert.ToBoolean(dr["Cuestionario"]);
                    LstAccesoOperacionesEmpresa.Add(AccesoOperacionesRol);
                }
                return LstAccesoOperacionesEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerPrivilegiosPorRol(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Modulo.IdModulo, Modulo.DescModulo, SubModulo.IdSubModulo, SubModulo.DescSubModulo, " +
                                    "AccesoOperaciones.Alta, AccesoOperaciones.Baja, AccesoOperaciones.Consulta, AccesoOperaciones.Modificacion " +
                                    "AccesoOperaciones.Envio, AccesoOperaciones.Seguimiento, AccesoOperaciones.Consulta, AccesoOperaciones.Diagnostico, " +
                                    "AccesoOperaciones.Cuestionario " +
                                    "FROM dbo.tb_AccesoOperacionesRol AccesoOperaciones " +
                                    "INNER JOIN dbo.tb_SubModulos SubModulo " +
                                    "ON SubModulo.IdSubModulo = AccesoOperaciones.IdSubModulo " +
                                    "INNER JOIN dbo.tb_AccesoSubModulosRol AccesoSubModulo " +
                                    "ON AccesoSubModulo.IdSubModulo = SubModulo.IdSubModulo " +
                                    "INNER JOIN dbo.tb_AccesoModulosRol AccesoModulo " +
                                    "ON AccesoModulo.IdModulo = SubModulo.IdModulo " +
                                    "INNER JOIN dbo.tb_Modulos Modulo " +
                                    "ON Modulo.IdModulo = AccesoModulo.IdModulo " +
                                    "WHERE Modulo.Estatus = 1 " +
                                    "AND SubModulo.Estatus = 1 " +
                                    "AND AccesoModulo.IdRol = " + IdRol + " " +
                                    "AND AccesoSubModulo.IdRol = " + IdRol + " " +
                                    "AND AccesoOperaciones.IdRol = " + IdRol + " " +
                                    "ORDER BY Modulo.DescModulo");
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

        public List<EntAccesoModulosRol> GetPrivilegiosModulosPorRol(int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegiosModulosPorRol(IdRol);
                List<EntAccesoModulosRol> LstAccesoModulosRol = new List<EntAccesoModulosRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoModulosRol AccesoModulosRol = new EntAccesoModulosRol();
                    AccesoModulosRol.Modulo = new EntModulos();
                    AccesoModulosRol.Modulo.IdModulo = Convert.ToInt32(dr["IdModulo"]);
                    AccesoModulosRol.AccesoModulo = Convert.ToBoolean(dr["AccesoModulo"]);
                    LstAccesoModulosRol.Add(AccesoModulosRol);
                }
                return LstAccesoModulosRol;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerPrivilegiosModulosPorRol(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdModulo, AccesoModulo " +
                                    "FROM dbo.tb_AccesoModulosRol " +
                                    "WHERE IdRol = " + IdRol);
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

        public List<EntAccesoSubModulosRol> GetPrivilegiosSubModulosPorRol(int IdRol)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegiosSubModulosPorRol(IdRol);
                List<EntAccesoSubModulosRol> LstAccesoSubModulosRol = new List<EntAccesoSubModulosRol>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAccesoSubModulosRol AccesoModulosRol = new EntAccesoSubModulosRol();
                    AccesoModulosRol.SubModulo = new EntSubModulos();
                    AccesoModulosRol.SubModulo.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    AccesoModulosRol.AccesoSubModulo = Convert.ToBoolean(dr["AccesoSubModulo"]);
                    LstAccesoSubModulosRol.Add(AccesoModulosRol);
                }
                return LstAccesoSubModulosRol;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerPrivilegiosSubModulosPorRol(int IdRol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdSubModulo, AccesoSubModulo " +
                                    "FROM dbo.tb_AccesoSubModulosRol " +
                                    "WHERE IdRol = " + IdRol);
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

        public int ActualizarRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_Roles " +
                                    "SET DescRol = '" + Rol.DescRol + "', " +
                                    "Estatus = " + Rol.Estatus + " " +
                                    "WHERE IdRol = " + Rol.IdRol);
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

        public int VerificarModulosExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT COUNT(IdModulo) " +
                                    "FROM dbo.tb_AccesoModulosRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    int Modulos = Convert.ToInt32(com.ExecuteScalar());

                    return Modulos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminarModulosExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE dbo.tb_AccesoModulosRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas += com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarAccesosModulosPorRol(List<EntAccesoModulosRol> LstAccesoModulosRol, EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntAccesoModulosRol AccesoModulosRol in LstAccesoModulosRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("UPDATE dbo.tb_AccesoModulosRol " +
                                        "SET AccesoModulo = " + Convert.ToInt32(AccesoModulosRol.AccesoModulo) + " " +
                                        "WHERE IdModulo = " + AccesoModulosRol.Modulo.IdModulo + " " +
                                        "AND IdRol = " + Rol.IdRol);
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);

                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int VerificarSubModulosExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT COUNT(IdSubModulo) " +
                                    "FROM dbo.tb_AccesoSubModulosRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    int SubModulos = Convert.ToInt32(com.ExecuteScalar());

                    return SubModulos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminarSubModulosExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE dbo.tb_AccesoSubModulosRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas += com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarAccesosSubModulosPorRol(List<EntAccesoSubModulosRol> LstAccesoSubModulosRol, EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntAccesoSubModulosRol AccesoSubModulosRol in LstAccesoSubModulosRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("UPDATE dbo.tb_AccesoSubModulosRol " +
                                        "SET AccesoSubModulo = " + Convert.ToInt32(AccesoSubModulosRol.AccesoSubModulo) + " " +
                                        "WHERE IdSubModulo = " + AccesoSubModulosRol.SubModulo.IdSubModulo + " " +
                                        "AND IdRol = " + Rol.IdRol);
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);

                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int VerificarOperacionesExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT COUNT(IdSubModulo) " +
                                    "FROM dbo.tb_AccesoOperacionesRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    int Operaciones = Convert.ToInt32(com.ExecuteScalar());

                    return Operaciones;
                }
            }            
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminarOperacionesExistentesPorRol(EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE dbo.tb_AccesoOperacionesRol " +
                                    "WHERE IdRol = " + Rol.IdRol);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas += com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarAccesosOperacionesPorRol(List<EntAccesoOperacionesRol> LstAccesoOperacionesRol, EntRoles Rol)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntAccesoOperacionesRol AccesoOperacionesRol in LstAccesoOperacionesRol)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("UPDATE dbo.tb_AccesoOperacionesRol " +
                                        "SET Alta = " + Convert.ToInt32(AccesoOperacionesRol.Alta) + ", " +
                                        "Baja = " + Convert.ToInt32(AccesoOperacionesRol.Baja) + ", " +
                                        "Consulta = " + Convert.ToInt32(AccesoOperacionesRol.Consulta) + ", " +
                                        "Modificacion = " + Convert.ToInt32(AccesoOperacionesRol.Modificacion) + " " +
                                        "WHERE IdSubModulo = " + AccesoOperacionesRol.SubModulo.IdSubModulo + " " +
                                        "AND IdRol = " + Rol.IdRol);
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);

                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerModuloPorUrl(string Url, int idRol, string accion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(string.Format(@"SELECT SubModulo.IdSubModulo, SubModulo.DescSubModulo, 
                    Modulo.IdModulo, Modulo.DescModulo
                    FROM tb_SubModulos SubModulo
                    INNER JOIN tb_Modulos Modulo
                    ON Modulo.IdModulo = SubModulo.IdModulo
                    INNER JOIN tb_AccesoSubModulosRol subModuloRol 
                    ON subModuloRol.IdSubModulo = SubModulo.IdSubModulo
                    INNER JOIN (SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '1' AS idTipo, 
                    'alta' AS descTipo, tipoOperacion.Alta AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '2' AS idTipo, 
                    'baja' AS descTipo, tipoOperacion.Baja AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '3' AS idTipo, 
                    'consulta' AS descTipo, tipoOperacion.Consulta AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '4' AS idTipo, 
                    'modificacion' AS descTipo, tipoOperacion.Modificacion AS permiso
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '5' AS idTipo, 
                    'envio' AS descTipo, tipoOperacion.Envio AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '6' AS idTipo, 
                    'seguimiento' AS descTipo, tipoOperacion.Seguimiento AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '7' AS idTipo, 
                    'diagnostico' AS descTipo, tipoOperacion.Diagnostico AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '8' AS idTipo, 
                    'cuestionario' AS descTipo, tipoOperacion.Cuestionario AS permiso
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '9' AS idTipo, 
                    'herramienta' AS descTipo, tipoOperacion.Herramienta AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '10' AS idTipo, 
                    'nom035' AS descTipo, tipoOperacion.NOM035 AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion
                    UNION
                    SELECT tipoOperacion.IdSubModulo, tipoOperacion.IdRol, '11' AS idTipo, 
                    'preguntasFrecuentes' AS descTipo, tipoOperacion.PreguntasFrecuentes AS permiso 
                    FROM tb_AccesoOperacionesRol tipoOperacion) operacionRol
                    ON operacionRol.IdSubModulo = SubModulo.IdSubModulo
                    AND operacionRol.IdRol = subModuloRol.IdRol
                    WHERE SubModulo.URL = '{0}'
                    AND (subModuloRol.AccesoSubModulo = 1 OR subModuloRol.AccesoSubModulo = 0 AND subModuloRol.IdRol = 3)
                    AND subModuloRol.IdRol = {1}
                    AND operacionRol.idTipo = '{2}'
                    AND (operacionRol.permiso = 1 OR SubModulo.URL LIKE '%[0-9]%')", Url, idRol, accion));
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

        public EntSubModulos GetModuloPorUrl(string Url, int idRol, string accion)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerModuloPorUrl(Url, idRol, accion);
                EntSubModulos SubModulos = new EntSubModulos();
                foreach (DataRow dr in dt.Rows)
                {
                    SubModulos.IdSubModulo = Convert.ToInt32(dr["IdSubModulo"]);
                    SubModulos.DescSubModulo = dr["DescSubModulo"].ToString();
                    SubModulos.Modulo = new EntModulos();
                    SubModulos.Modulo.IdModulo = Convert.ToInt32(dr["IdModulo"]);
                    SubModulos.Modulo.DescModulo = dr["DescModulo"].ToString();
                }
                return SubModulos;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}