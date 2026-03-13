using System;
using System.Text;
using com.inssoftmx.Entity;
using System.Data;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatSeguridadAcceso 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public EntSeguridad ObtenerParametroValidaPatrones(int IdEmpresa)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerTablaParametrosValidarPatrones(IdEmpresa);
                EntSeguridad Seguridad = new EntSeguridad();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Seguridad.ValidaPatrones = Convert.ToBoolean(dr["ValidaPatrones"]);
                    }
                }

                return Seguridad;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTablaParametrosValidarPatrones(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT ValidarPatrones FROM tb_ConfiguracionEmpresa WHERE IdEmpresa = " + IdEmpresa);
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
        
        public string ObtenerCorreoUsuario(int IdEmpresa, string IdEmpleado, string TipoUsuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT dbo.decryptValue(EMail) FROM dbo.tb_Empleados  WHERE NoColaborador = '" + IdEmpleado + "' AND IdEmpresa= " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntSeguridad ObtenerParametrosSeguridad(int IdEmpresa)
        {
            try{
                DataTable dt = new DataTable();
                dt = ObtenerTablaParametrosSeguridad(IdEmpresa);
                EntSeguridad Seguridad = new EntSeguridad();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Seguridad.MinCaracteresStaff = dr["MinCaracteresStaff"].ToString();
                        Seguridad.MaxCaracteresStaff = dr["MaxCaracteresStaff"].ToString();
                        Seguridad.MinCaracteresColaborador = dr["MinCaracteresColaborador"].ToString();
                        Seguridad.MaxCaracteresColaborador = dr["MaxCaracteresColaborador"].ToString();
                        Seguridad.AceptaNumeros = Convert.ToBoolean(dr["AceptaNumeros"]);
                        Seguridad.AceptaMayusculas = Convert.ToBoolean(dr["AceptaMayusculas"]);
                        Seguridad.AceptaMinusculas = Convert.ToBoolean(dr["AceptaMinusculas"]);
                        Seguridad.AceptaCaracteresEspeciales = Convert.ToBoolean(dr["AceptaCaracteresEspeciales"]);
                        Seguridad.CaracteresEspeciales = dr["TipoCaracteresEspeciales"].ToString();
                    }
                }

                return Seguridad;
            }            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTablaParametrosSeguridad(int IdEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT MinCaracteresstaff, MaxCaracteresStaff, MinCaracteresColaborador, MaxCaracteresColaborador, AceptaNumeros, " +
                            "AceptaMayusculas, AceptaMinusculas, AceptaCaracteresEspeciales, TipoCaracteresEspeciales " +
                            "FROM tb_ConfiguracionEmpresa " +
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
            finally
            {
                connection.Close();
            }
        }

        public int ExisteUsuario(string Usuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("sELECT 1 FROM dbo.tb_AccesoUsuariosStaff  WHERE UsuarioStaff = '" + Usuario + "' AND IdEstatus = 1 ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? 0 : int.Parse(dt.Rows[0][0].ToString());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int AgregarIntento(string Usuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int Intentos = ObtenerIntentos(Usuario);
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuariosStaff SET intentos= " + (Intentos + 1) + "   WHERE UsuarioStaff = '" + Usuario + "' ");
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

        public int ObtenerIntentos(string Usuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Intentos FROM dbo.tb_AccesoUsuariosStaff WHERE UsuarioStaff = '" + Usuario);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? 0 : int.Parse(dt.Rows[0][0].ToString());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerIntentosPorEmpresa(string Usuario)
        {            
           try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IntentosLogin FROM dbo.tb_ConfiguracionEmpresa WHERE IdEmpresa IN (SELECT IdEmpresa FROM dbo.tb_AccesoUsuariosStaff staff JOIN dbo.tb_Empleados emple ON emple.IdEmpleado = staff.IdEmpleado  WHERE  UsuarioStaff =  '" + Usuario + ")");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? 0 : int.Parse(dt.Rows[0][0].ToString());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ModificarEstatusAcceso(string Usuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuariosStaff SET IdEstatus = 3  WHERE UsuarioStaff = '" + Usuario + "'");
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


        public int ObtenerNumeroPasswords(string IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT ContrasenasGuardadas FROM tb_ConfiguracionEmpresa WHERE IdEmpresa = " + IdEmpresa + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? 0 : int.Parse(dt.Rows[0][0].ToString());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ValidarAntecedentesPassword(string IdEmpresa, string IdEmpleado, string NuevaContrasena, int NumeroPasswordsValidados)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 1 FROM tb_AntecedentesContrasenaUsuarios  WHERE '" + NuevaContrasena + "' IN ");
                    Query.Append("(SELECT TOP " + NumeroPasswordsValidados + " ant.Passwd FROM tb_AntecedentesContrasenaUsuarios ant ");
                    Query.Append("JOIN dbo.tb_Empleados empl ON empl.IdEmpleado = ant.IdEmpleado ");
                    Query.Append("JOIN dbo.tb_Empresas  emp  ON emp.IdEmpresa = empl.IdEmpresa ");
                    Query.Append("WHERE emp.IdEmpresa = " + IdEmpresa + "   AND ant.IdEmpleado = " + IdEmpleado + "  AND ant.Estatus = 1 AND ant.TipoUsuario= 1  ORDER BY ant.FechaPasswd DESC)");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? "0" : dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DateTime ObtenerFechaUltimoCambioContrasena(int IdEmpresa, string IdEmpleado, string TipoUsuario)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 ant.Passwd FROM tb_AntecedentesContrasenaUsuarios ant ");
                    Query.Append("JOIN dbo.tb_Empleados empl ON empl.IdEmpleado = ant.IdEmpleado ");
                    Query.Append("JOIN dbo.tb_Empresas  emp  ON emp.IdEmpresa = empl.IdEmpresa ");
                    Query.Append("WHERE emp.IdEmpresa = " + IdEmpresa + "   AND ant.IdEmpleado = " + IdEmpleado + "  AND ant.Estatus = 1 AND ant.TipoUsuario= 1  ORDER BY ant.FechaPasswd DESC");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? DateTime.Now : Convert.ToDateTime(dt.Rows[0][0].ToString());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerVigenciaContrasena(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT DiasVigenciaContrasena FROM tb_ConfiguracionEmpresa WHERE IdEmpresa = " + IdEmpresa + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return (dt.Rows.Count == 0) ? 0 : int.Parse(dt.Rows[0][0].ToString());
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