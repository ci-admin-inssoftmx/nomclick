using System;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatConfiguracionesEmpresas
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerListaConfiguraciones(int IdEmpresa) {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT Id, IdEmpresa, ContraseñasGuardadas, MinCaracteresStaff, MaxCaracteresStaff, MinCaracteresColaborador, MaxCaracteresColaborador, 
                        AceptaNumeros, AceptaMayusculas, AceptaMinusculas, AceptaCaracteresEspeciales, TipoCaracteresEspeciales, ValidarPatrones,
                        DiasVigenciaContraseña, DiasVigenciaUsuarioBloqueo, DiasVigenciaUsuarioInactivo, IntentosLogin, MinutosTiempoSesionActiva,
                        SemillaEncriptacion, ApikeyPush FROM tb_ConfiguracionEmpresa WHERE IdEmpresa = " + IdEmpresa);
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

        public EntConfiguracionEmpresas GetConfiguracionesPorIdEmpresa(int IdEmpresa) {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerListaConfiguraciones(IdEmpresa);
                EntConfiguracionEmpresas ConfiguracionEmpresa = new EntConfiguracionEmpresas();

                foreach (DataRow dr in dt.Rows)
                {
                    ConfiguracionEmpresa.Empresa = new EntEmpresas();
                    ConfiguracionEmpresa.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                    ConfiguracionEmpresa.ContrasenasGuardadas = int.Parse(dr["ContrasenasGuardadas"].ToString());
                    ConfiguracionEmpresa.MinCaracteresStaff = int.Parse(dr["MinCaracteresStaff"].ToString());
                    ConfiguracionEmpresa.MaxCaracteresStaff = int.Parse(dr["MaxCaracteresStaff"].ToString());
                    ConfiguracionEmpresa.MinCaracterescolaborador = int.Parse(dr["MinCaracterescolaborador"].ToString());
                    ConfiguracionEmpresa.MaxCaracteresColaborador = int.Parse(dr["MaxCaracteresColaborador"].ToString());
                    ConfiguracionEmpresa.AceptaNumeros = Convert.ToBoolean(dr["AceptaNumeros"]);
                    ConfiguracionEmpresa.AceptaMayusculas = Convert.ToBoolean(dr["AceptaMayusculas"]);
                    ConfiguracionEmpresa.AceptaMinusculas = Convert.ToBoolean(dr["AceptaMinusculas"]);
                    ConfiguracionEmpresa.AceptaCaracteresEspeciales = Convert.ToBoolean(dr["AceptaCaracteresEspeciales"]);
                    ConfiguracionEmpresa.TipoCaracteresEspeciales = dr["TipoCaracteresEspeciales"].ToString();
                    ConfiguracionEmpresa.ValidarPatrones = Convert.ToBoolean(dr["ValidarPatrones"]);
                    ConfiguracionEmpresa.DiasVigenciaContrasena = int.Parse(dr["DiasVigenciaContrasena"].ToString());
                    ConfiguracionEmpresa.DiasVigenciaUsuarioBloqueo = int.Parse(dr["DiasVigenciaUsuarioBloqueo"].ToString());
                    ConfiguracionEmpresa.DiasVigenciaUsuarioInactivo = int.Parse(dr["DiasVigenciaUsuarioInactivo"].ToString());
                    ConfiguracionEmpresa.IntentosLogin = int.Parse(dr["IntentosLogin"].ToString());
                    ConfiguracionEmpresa.MinutosTiempoSesionActiva = int.Parse(dr["MinutosTiempoSesionActiva"].ToString());
                    ConfiguracionEmpresa.SemillaEncriptacion = dr["SemillaEncriptacion"].ToString();
                    ConfiguracionEmpresa.ApikeyPush = dr["ApikeyPush"].ToString();

                }

                return ConfiguracionEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerTiempoSesionActivaPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT MinutosTiempoSesionActiva " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int TiempoSesionActiva = 0;
                    connection.Open();
                    TiempoSesionActiva = Convert.ToInt32(com.ExecuteScalar());

                    return TiempoSesionActiva;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerIntentosPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IntentosLogin " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IntentosEmpresa = 0;
                    connection.Open();
                    IntentosEmpresa = Convert.ToInt32(com.ExecuteScalar());

                    return IntentosEmpresa;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerDiasVigenciaContrasenaPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT DiasVigenciaContrasena " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int DiasBloquedo = 0;
                    connection.Open();
                    DiasBloquedo = Convert.ToInt32(com.ExecuteScalar());

                    return DiasBloquedo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerMaximoCaracteresStaff(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT MaxCaracteresStaff " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int MaxCaracteresStaff = 0;
                    connection.Open();
                    MaxCaracteresStaff = Convert.ToInt32(com.ExecuteScalar());

                    return MaxCaracteresStaff;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ObtenerCaracteresEspecialesPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TipoCaracteresEspeciales " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string CaracteresEspeciales = string.Empty;
                    connection.Open();
                    CaracteresEspeciales = Convert.ToString(com.ExecuteScalar());

                    return CaracteresEspeciales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public bool VerificarValidacionPatronesTeclado(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT ValidarPatrones " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool ValidarPatrones = false;
                    connection.Open();
                    ValidarPatrones = Convert.ToBoolean(com.ExecuteScalar());

                    return ValidarPatrones;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerParametrosConfiguracionPassword(int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AceptaNumeros, AceptaMayusculas, AceptaMinusculas, AceptaCaracteresEspeciales, TipoCaracteresEspeciales, MinCaracteresStaff, MaxCaracteresStaff " +
                                    "FROM dbo.tb_ConfiguracionEmpresa " +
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

        public EntConfiguracionEmpresas GetParametrosConfiguracionPassword(int IdEmpresa)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerParametrosConfiguracionPassword(IdEmpresa);
                EntConfiguracionEmpresas ConfiguracionEmpresa = new EntConfiguracionEmpresas();

                foreach (DataRow dr in dt.Rows)
                {
                    ConfiguracionEmpresa.Empresa = new EntEmpresas();
                    ConfiguracionEmpresa.AceptaNumeros = Convert.ToBoolean(dr["AceptaNumeros"]);
                    ConfiguracionEmpresa.AceptaMayusculas = Convert.ToBoolean(dr["AceptaMayusculas"]);
                    ConfiguracionEmpresa.AceptaMinusculas = Convert.ToBoolean(dr["AceptaMinusculas"]);
                    ConfiguracionEmpresa.AceptaCaracteresEspeciales = Convert.ToBoolean(dr["AceptaCaracteresEspeciales"]);
                    ConfiguracionEmpresa.TipoCaracteresEspeciales = dr["TipoCaracteresEspeciales"].ToString();
                    ConfiguracionEmpresa.MinCaracteresStaff = Convert.ToInt32(dr["MinCaracteresStaff"]);
                    ConfiguracionEmpresa.MaxCaracteresStaff = Convert.ToInt32(dr["MaxCaracteresStaff"]);
                }

                return ConfiguracionEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}