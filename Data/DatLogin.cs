using com.inssoftmx.Entity;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatLogin 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public bool VerificarUsuarioExistente(string tipoAcceso, string Usuario)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT 1 FROM dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "WHERE Usuario" + tipoAcceso + " = '" + Usuario + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool Existe = false;
                    connection.Open();
                    Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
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
        
        public EntAccesoUsuarios GetUsuarioPasswordActivo(string tipoAcceso, string Usuario, string Password)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerUsuarioPasswordActivo(tipoAcceso, Usuario, Password);
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                foreach (DataRow dr in dt.Rows)
                {
                    AccesoUsuario.Empleado = new EntEmpleado();
                    AccesoUsuario.Empleado.Empresa = new EntEmpresas();
                    AccesoUsuario.Empleado.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);         
                    AccesoUsuario.Empleado.Empresa.IdEmpresaPadre = DBNull.Value.Equals(dr["IdEmpresaPadre"]) ? 0 :Convert.ToInt32(dr["IdEmpresaPadre"]);
                    AccesoUsuario.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    AccesoUsuario.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    AccesoUsuario.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    AccesoUsuario.Empleado.Nombres = dr["Nombres"].ToString();
                    AccesoUsuario.Empleado.EntCentroDeTrabajoList = new DatPersonalEmpresa().obtenerCentrosDeTrabajoPorIdEmpleado(AccesoUsuario.Empleado.IdEmpleado);
                    AccesoUsuario.Rol = new EntRoles();
                    AccesoUsuario.Rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                    AccesoUsuario.Rol.DescRol = dr["DescRol"].ToString();
                    AccesoUsuario.AvisoPrivacidad = Convert.ToInt32(dr["AvisoPrivacidad"]);
                    AccesoUsuario.EstatusCambioContrasena = Convert.ToInt32(dr["EstatusCambioContrasena"]);
                    AccesoUsuario.Estatus = new EntCatEstatus();
                    AccesoUsuario.Estatus.IdEstatus = Convert.ToInt32(dr["IdEstatus"]);
                    AccesoUsuario.Intentos = Convert.ToInt32(dr["Intentos"]);
                    AccesoUsuario.IntentosLogin = Convert.ToInt32(dr["IntentosLogin"]);

                }
                return AccesoUsuario;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerUsuarioPasswordActivo(string tipoAcceso, string Usuario, string Password)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT distinct  empresa.IdEmpresaPadre, empleado.IdEmpresa, " +
                             "dbo.decryptValue(empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                             "dbo.decryptValue(empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                             "dbo.decryptValue(empleado.Nombres) AS Nombres, " +
                             "acceso.IdRol, rol.DescRol, " +
                             "acceso.AvisoPrivacidad, " +
                             "acceso.EstatusCambioContrasena, " +
                             "acceso.IdEmpleado, " +
                             "acceso.Intentos, " +
                             "acceso.IdEstatus, " +
                             "configuracion.IntentosLogin, " +
                             "configuracion.TipoCaracteresEspeciales, " +
                             "configuracion.DiasVigenciaContrasena, " +
                             "configuracion.MaxCaracteres" + tipoAcceso + " " +
                             "FROM dbo.tb_AccesoUsuarios" + tipoAcceso + " as acceso, " +
                             "dbo.tb_Empleados as empleado, " +
                             "dbo.tb_Empresas as empresa, " +
                             "dbo.tb_Roles as rol, " +
                             "dbo.tb_ConfiguracionEmpresa as configuracion " +
                             "WHERE acceso.Usuario" + tipoAcceso + " = '" + Usuario + "' " +
                             "and empleado.IdEmpresa = empresa.IdEmpresa " +
                             "and acceso.PasswordEncriptado =  '" + Password + "' " +
                             "and configuracion.IdEmpresa = empresa.IdEmpresa " +
                             "and rol.IdRol = acceso.IdRol " +
                             "and empleado.IdEmpleado = acceso.IdEmpleado");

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

        public string ObtenerAvisoPrivacidad(int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AvisoPrivacidad " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string AvisoPrivacidad = string.Empty;
                    connection.Open();
                    AvisoPrivacidad = com.ExecuteScalar().ToString();

                    return AvisoPrivacidad;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public static DataTable enviaCorreoInformativo(string idEmpresa, int tipoEnvio)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
         
                throw new ApplicationException(ex.Message);
            }

            return null;
        }

        public int ActualizarEstatusAvisoPrivacidad(string tipoAcceso, int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "SET AvisoPrivacidad = 1, " +
                                    "FechaAvisoPrivacidad = GETDATE() " +
                                    "WHERE IdEmpleado = " + IdEmpleado);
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

        public EntConfEmpRecuperacionContrasena getinfoEmpresaRecuperacionContraseña(int idEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInfoEmpresaRecuperacionContraseña(idEmpresa);
                EntConfEmpRecuperacionContrasena infoEmpresaRecuperacionContraseña = new EntConfEmpRecuperacionContrasena();
                foreach (DataRow dr in dt.Rows)
                {
                    infoEmpresaRecuperacionContraseña.minutosValidacionToken = Convert.ToInt32(dr["minutos"]);
                    infoEmpresaRecuperacionContraseña.bodyHtmlEmp = dr["body"].ToString();
                    infoEmpresaRecuperacionContraseña.urlRedirectEmp = dr["url"].ToString();
                    infoEmpresaRecuperacionContraseña.mailRemitente = dr["remitente"].ToString();
                    
                }
                return infoEmpresaRecuperacionContraseña;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerInfoEmpresaRecuperacionContraseña(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select MinValidacionCodigoContrasena minutos, BodyHtmlRecuperacionContrasena body, urlRecuperacionContrasena url, mailRemitente remitente from dbo.tb_ConfiguracionEmpresa where IdEmpresa = '" + idEmpresa + "'");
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

        public int ActualizarContrasena(string tipoAcceso, int IdEmpleado, string CryptoPassword)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string queryActualizarPwd = "UPDATE tb_AccesoUsuarios" + tipoAcceso +" " +
                                                "SET PasswordEncriptado = @Passwd, " +
                                                "EstatusCambioContrasena = 1 " +
                                                "WHERE IdEmpleado = @IdEmpleado";

                    string queryInsertarAntPwd = @"INSERT INTO tb_AntecedentesContrasenaUsuarios
                                                (IdEmpleado, Passwd, FechaPasswd, Estatus, TipoUsuario)
                                                VALUES(@IdEmpleado, @Passwd, GETDATE(), 1, 1)";

                    SqlCommand comActualizar = new SqlCommand(queryActualizarPwd, connection);
                    comActualizar.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    comActualizar.Parameters.AddWithValue("@Passwd", CryptoPassword);

                    SqlCommand comInsertar = new SqlCommand(queryInsertarAntPwd, connection);
                    comInsertar.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    comInsertar.Parameters.AddWithValue("@Passwd", CryptoPassword);

                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = comActualizar.ExecuteNonQuery();

                    if (LineasAfectadas > 0)
                    {
                        comInsertar.ExecuteNonQuery();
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

        public bool VerificarUsuarioPassword(string Usuario, string CryptoPassword)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT 1 " +
                                    "FROM dbo.tb_AccesoUsuariosStaff " +
                                    "WHERE UsuarioStaff = '" + Usuario + "' " +
                                    "AND PasswordEncriptado = '" + CryptoPassword + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool Existe = false;
                    connection.Open();
                    Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntCatEstatus GetEstatusEmpleado(string Usuario, string CryptoPassword)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEstatusEmpleado(Usuario, CryptoPassword);
                EntCatEstatus Estatus = new EntCatEstatus();
                foreach (DataRow dr in dt.Rows)
                {
                    Estatus.IdEstatus = Convert.ToInt32(dr["IdEstatus"]);
                    Estatus.DescripcionEstatus = dr["DescripcionEstatus"].ToString();
                }
                return Estatus;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEstatusEmpleado(string Usuario, string CryptoPassword)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Estatus.IdEstatus, Estatus.DescripcionEstatus " +
                                    "FROM dbo.tb_AccesoUsuariosStaff Usuario " +
                                    "INNER JOIN tb_CatEstatus Estatus " +
                                    "ON Usuario.IdEstatus = Estatus.IdEstatus " +
                                    "WHERE UsuarioStaff = '" + Usuario + "' " +
                                    "AND PasswordEncriptado = '" + CryptoPassword + "'");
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

        public int ObtenerIntentosUsuario(string tipoAcceso, string Usuario)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Intentos " +
                                    "FROM dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "WHERE Usuario" + tipoAcceso + " = '" + Usuario + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Intentos = 0;
                    connection.Open();
                    Intentos = Convert.ToInt32(com.ExecuteScalar());

                    return Intentos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int AgregarIntentoFallidoLogin(string tipoAcceso, string Usuario, int Intentos)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "SET Intentos = " + Intentos + " " +
                                    "WHERE Usuario" + tipoAcceso + " = '" + Usuario + "'");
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

        public int ObtenerEmpresaPorUsuario(string tipoAcceso, string Usuario)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empleado.IdEmpresa " +
                                    "FROM dbo.tb_Empleados Empleado " +
                                    "INNER JOIN dbo.tb_AccesoUsuarios" + tipoAcceso + " Usuario " +
                                    "ON Usuario.IdEmpleado = Empleado.IdEmpleado " +
                                    "WHERE Usuario.Usuario" + tipoAcceso + " = '" + Usuario + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdEmpresa = 0;
                    connection.Open();
                    IdEmpresa = Convert.ToInt32(com.ExecuteScalar());

                    return IdEmpresa;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DateTime ObtenerFechaUltimoCambioContrasena(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 FechaPasswd " +
                                    "FROM tb_AntecedentesContrasenaUsuarios " +
                                    "WHERE TipoUSuario = 1 " +
                                    "AND Estatus = 1 " +
                                    "AND IdEmpleado = " + IdEmpleado + " " +
                                    "ORDER BY FechaPasswd DESC");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    DateTime FechaUltimoCambio;
                    connection.Open();
                    FechaUltimoCambio = Convert.ToDateTime(com.ExecuteScalar());

                    return FechaUltimoCambio;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarEstatusSuspendidoEmpleado(string tipoAcceso, string Usuario)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "SET IdEstatus = 3 " +
                                    "WHERE Usuario" + tipoAcceso + " = '" + Usuario + "'");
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

        public int ReiniciarIntentos(string tipoAcceso, int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "SET Intentos = 0 " +
                                    "WHERE IdEmpleado = " + IdEmpleado);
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

        public bool BuscaCorreoValido(string tipoAcceso, string correo, string usuarioAcceso)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT 1 FROM tb_Empleados empleado
                        INNER JOIN tb_AccesoUsuarios" + tipoAcceso + " usuarioAcceso ON empleado.IdEmpleado = usuarioAcceso.IdEmpleado " +
                        "WHERE dbo.decryptValue(empleado.Email) = '" + correo + "'" +
                        "AND usuarioAcceso.Usuario" + tipoAcceso + " = '" + usuarioAcceso + "'"); ;
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool Existe = false;
                    connection.Open();
                    Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntAccesoUsuarios getInfoUsuario(string tipoAcceso, string correo, string usuarioAcceso)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInfoUsuario(tipoAcceso, correo, usuarioAcceso);
                EntAccesoUsuarios infoUsuario = new EntAccesoUsuarios();
                foreach (DataRow dr in dt.Rows)
                {
                    infoUsuario.Empleado = new EntEmpleado();
                    infoUsuario.Empleado.Empresa = new EntEmpresas();
                    infoUsuario.Empleado.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    infoUsuario.Empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    infoUsuario.Empleado.NoColaborador = dr["noColaborador"].ToString();
                    infoUsuario.Empleado.Nombres = dr["nombre"].ToString();
                }
                return infoUsuario;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerInfoUsuario(string tipoAcceso, string correo, string usuarioAcceso)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT empleado.IdEmpleado AS idEmpleado, empleado.IdEmpresa AS idEmpresa, 
                        empleado.NoColaborador AS noColaborador, dbo.decryptValue(empleado.Nombres) AS nombre
                        FROM tb_Empleados empleado
                        INNER JOIN tb_AccesoUsuarios" + tipoAcceso + " usuarioAcceso ON empleado.IdEmpleado = usuarioAcceso.IdEmpleado " +
                        "WHERE dbo.decryptValue(empleado.Email) = '" + correo + "'"+
                        "AND usuarioAcceso.Usuario" + tipoAcceso + " = '" + usuarioAcceso + "'");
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

        public EntRecuperacionContrasena getInfoRecuperacionContrasena(int idEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInfoRecuperacionContrasena(idEmpleado);
                EntRecuperacionContrasena infoRecuperacionContrasena = new EntRecuperacionContrasena();
                foreach (DataRow dr in dt.Rows)
                {
                    infoRecuperacionContrasena.idCodigo = Convert.ToInt32(dr["idCodigo"]);
                    infoRecuperacionContrasena.codigoContrasena = dr["codigoContrasena"].ToString();
                    infoRecuperacionContrasena.idEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    infoRecuperacionContrasena.fechaLimite = Convert.ToDateTime(dr["fechaLimite"].ToString());
                    infoRecuperacionContrasena.status = Convert.ToInt32(dr["estatus"]);
                    infoRecuperacionContrasena.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    infoRecuperacionContrasena.fechaStatus = Convert.ToDateTime(dr["fechaEstatus"]);
                   
                }
                return infoRecuperacionContrasena;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerInfoRecuperacionContrasena(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT idCodigo,codigoContrasena,idEmpleado,fechaLimite,estatus, " +
                                    "idEmpresa,fechaEstatus FROM dbo.tb_CodigoRecuperacionContrasena " +
                                    "where idEmpleado = '" + idEmpleado + "'");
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

        public EntRecuperacionContrasena getInfoRecuperacionContrasenaByCode(string codigo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInfoRecuperacionContrasenaByCode(codigo);
                EntRecuperacionContrasena infoRecuperacionContrasena = new EntRecuperacionContrasena();
                foreach (DataRow dr in dt.Rows)
                {
                    infoRecuperacionContrasena.idCodigo = Convert.ToInt32(dr["idCodigo"]);
                    infoRecuperacionContrasena.codigoContrasena = dr["codigoContrasena"].ToString();
                    infoRecuperacionContrasena.idEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    infoRecuperacionContrasena.fechaLimite = Convert.ToDateTime(dr["fechaLimite"].ToString());
                    infoRecuperacionContrasena.status = Convert.ToInt32(dr["estatus"]);
                    infoRecuperacionContrasena.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    infoRecuperacionContrasena.fechaStatus = Convert.ToDateTime(dr["fechaEstatus"]);
                }

                return infoRecuperacionContrasena;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        private DataTable obtenerInfoRecuperacionContrasenaByCode(string codigo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT idCodigo,codigoContrasena,idEmpleado,fechaLimite,estatus, " +
                                    "idEmpresa,fechaEstatus FROM dbo.tb_CodigoRecuperacionContrasena " +
                                    "where codigoContrasena = '" + codigo + "'");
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

        public int insertInfoCodigoContrasena(EntRecuperacionContrasena infoRecuperacionContrasena)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" INSERT INTO dbo.tb_CodigoRecuperacionContrasena");
                    Query.Append("(codigoContrasena,");
                    Query.Append("idEmpleado,");
                    Query.Append("fechaLimite,");
                    Query.Append("estatus,");
                    Query.Append("idEmpresa,");
                    Query.Append("fechaEstatus)");
                    Query.Append("VALUES(");
                    Query.Append("'" + infoRecuperacionContrasena.codigoContrasena + "', ");
                    Query.Append("" + infoRecuperacionContrasena.idEmpleado + ",");
                    Query.Append("'" + infoRecuperacionContrasena.fechaLimite.ToString("dd/MM/yyyy HH:mm:ss") + "',");
                    Query.Append("" + infoRecuperacionContrasena.status + ",");
                    Query.Append("" + infoRecuperacionContrasena.idEmpresa + ",");
                    Query.Append("'" + infoRecuperacionContrasena.fechaStatus.ToString("dd/MM/yyyy") + "'");
                    Query.Append(")");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int estatus = 0;
                    connection.Open();
                    estatus = com.ExecuteNonQuery();

                    return estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int updateInfoCodigoContrasena(EntRecuperacionContrasena infoRecuperacionContrasena)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" UPDATE dbo.tb_CodigoRecuperacionContrasena " +
                   "SET codigoContrasena = '" + infoRecuperacionContrasena.codigoContrasena + "', " +
                   "idEmpleado = " + infoRecuperacionContrasena.idEmpleado + ", " +
                   "fechaLimite = '" + infoRecuperacionContrasena.fechaLimite.ToString("dd/MM/yyyy HH:mm:ss") + "', " +
                   "estatus = " + infoRecuperacionContrasena.status + ", " +
                   "idEmpresa = " + infoRecuperacionContrasena.idEmpresa + "," +
                   "fechaEstatus = '" + infoRecuperacionContrasena.fechaStatus.ToString("dd/MM/yyyy") + "' " +
                   "WHERE idEmpleado = " + infoRecuperacionContrasena.idEmpleado);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int estatus = 0;
                    connection.Open();
                    estatus = com.ExecuteNonQuery();
                    
                    return estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Valida si el rol del usuario es Master.
        /// </summary>
        /// <returns>True si es Master, en caso contrario false.</returns>
        public bool esMaster(int idEmpleado)
        {
            bool resultado = false;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(staff.IdEmpleado) tipo FROM tb_AccesoUsuariosStaff staff 
                                     WHERE staff.IdRol IN ((SELECT cv.clave FROM tb_CatValores cv WHERE cv.idGrupo = 19))
                                     AND staff.IdEmpleado = @idEmpleado";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;

                    connection.Open();

                    int numFilas = Convert.ToInt16(comQuery.ExecuteScalar());

                    resultado = numFilas > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }
    }
}